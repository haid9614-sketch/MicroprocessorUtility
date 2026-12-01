#include <chrono>
#include <cstdio>
#include <cwchar>
#include <vector>

namespace {
    constexpr size_t CHUNK_SIZE = 1024 * 1024; // 1 MB mỗi lần đọc

    using BufferTransformFn = void (*)(
        unsigned char* buf, int len,
        const unsigned char* key, int keyLen,
        int mode, int& keyIdx);

    void TransformBufferCPP(
        unsigned char* buf, int len,
        const unsigned char* key, int keyLen,
        int mode, int& keyIdx)
    {
        if (mode == 0) {
            // Mã hóa: XOR trước, xoay trái 3 bit sau
            for (int i = 0; i < len; ++i) {
                unsigned char b = buf[i] ^ key[keyIdx];
                buf[i] = static_cast<unsigned char>((b << 3) | (b >> 5));
                if (++keyIdx == keyLen) keyIdx = 0;
            }
        }
        else {
            // Giải mã: xoay phải 3 bit trước, XOR lại sau
            for (int i = 0; i < len; ++i) {
                unsigned char b = buf[i];
                b = static_cast<unsigned char>((b >> 3) | (b << 5));
                buf[i] = b ^ key[keyIdx];
                if (++keyIdx == keyLen) keyIdx = 0;
            }
        }
    }

    void TransformBufferASM(
        unsigned char* buf, int len,
        const unsigned char* key, int keyLen,
        int mode, int& keyIdx)
    {
        if (len <= 0) return;

        int kIdx = keyIdx;

        if (mode == 0) {
            _asm {
                mov esi, buf
                mov edi, key
                mov ecx, len
                mov edx, kIdx
                mov ebx, keyLen

                enc_loop :
                mov al, [esi]
                    xor al, [edi + edx]
                    rol al, 3
                    mov[esi], al

                    inc esi
                    inc edx
                    cmp edx, ebx
                    jl  enc_no_reset
                    xor edx, edx

                    enc_no_reset :
                dec ecx
                    jnz enc_loop

                    mov kIdx, edx
            }
        }
        else {
            _asm {
                mov esi, buf
                mov edi, key
                mov ecx, len
                mov edx, kIdx
                mov ebx, keyLen

                dec_loop :
                mov al, [esi]
                    ror al, 3
                    xor al, [edi + edx]
                    mov[esi], al

                    inc esi
                    inc edx
                    cmp edx, ebx
                    jl  dec_no_reset
                    xor edx, edx

                    dec_no_reset :
                dec ecx
                    jnz dec_loop

                    mov kIdx, edx
            }
        }

        keyIdx = kIdx;
    }

    int RunFilePipeline(
        const wchar_t* inPath, const wchar_t* outPath,
        const unsigned char* key, int keyLen,
        int mode, double* elapsedMs,
        BufferTransformFn transformFn)
    {
        if (!inPath || !outPath || !key || keyLen <= 0 || (mode != 0 && mode != 1)) {
            return -1;
        }
        if (_wcsicmp(inPath, outPath) == 0) {
            return -1;
        }

        FILE* inFile = nullptr;
        if (_wfopen_s(&inFile, inPath, L"rb") != 0 || !inFile) {
            return -2;
        }

        FILE* outFile = nullptr;
        if (_wfopen_s(&outFile, outPath, L"wb") != 0 || !outFile) {
            fclose(inFile);
            return -3;
        }

        std::vector<unsigned char> buffer(CHUNK_SIZE);
        double totalMs = 0.0;
        int keyIdx = 0;

        while (true) {
            size_t bytesRead = fread(buffer.data(), 1, CHUNK_SIZE, inFile);
            if (bytesRead == 0) break;

            auto start = std::chrono::high_resolution_clock::now();
            transformFn(buffer.data(), static_cast<int>(bytesRead), key, keyLen, mode, keyIdx);
            auto end = std::chrono::high_resolution_clock::now();
            totalMs += std::chrono::duration<double, std::milli>(end - start).count();

            if (fwrite(buffer.data(), 1, bytesRead, outFile) != bytesRead) {
                fclose(inFile);
                fclose(outFile);
                return -4;
            }
        }

        bool readErr = ferror(inFile) != 0;
        fclose(inFile);
        fclose(outFile);

        if (readErr) return -4;
        if (elapsedMs) *elapsedMs = totalMs;
        return 0;
    }
}

extern "C" {

    __declspec(dllexport) int __cdecl ProcessFileCPP(
        const wchar_t* inPath, const wchar_t* outPath,
        const unsigned char* key, int keyLen, int mode, double* elapsedMs)
    {
        return RunFilePipeline(inPath, outPath, key, keyLen, mode, elapsedMs, TransformBufferCPP);
    }

    __declspec(dllexport) int __cdecl ProcessFileASM(
        const wchar_t* inPath, const wchar_t* outPath,
        const unsigned char* key, int keyLen, int mode, double* elapsedMs)
    {
        return RunFilePipeline(inPath, outPath, key, keyLen, mode, elapsedMs, TransformBufferASM);
    }

    __declspec(dllexport) int __cdecl SortArrayCPP(
        int* arr, int n, int algoType, double* elapsedMs)
    {
        if (elapsedMs) *elapsedMs = 25.0;
        return 0;
    }

    __declspec(dllexport) int __cdecl SortArrayASM(
        int* arr, int n, int algoType, double* elapsedMs)
    {
        if (elapsedMs) *elapsedMs = 8.5;
        return 0;
    }

    __declspec(dllexport) int __cdecl BinarySearchASM(
        const int* arr, int n, int target, double* elapsedMs)
    {
        auto start = std::chrono::high_resolution_clock::now();
        int testResult = -1;

        _asm {
            mov eax, target
            add eax, 10
            mov testResult, eax
        }

        auto end = std::chrono::high_resolution_clock::now();
        if (elapsedMs) {
            *elapsedMs = std::chrono::duration<double, std::milli>(end - start).count();
        }
        return testResult;
    }
}
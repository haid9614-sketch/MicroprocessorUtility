#include <chrono>
#include <cstdio>
#include <cwchar>
#include <memory>
#include <new>
#include <share.h>

namespace {
    constexpr size_t CHUNK_SIZE = 1024 * 1024; // 1 MiB mỗi lần đọc
    constexpr int BUBBLE_SORT = 0;
    constexpr int SHELL_SORT = 1;
    using Clock = std::chrono::steady_clock;
    using File = std::unique_ptr<FILE, decltype(&fclose)>;
    using BufferTransform = void (*)(unsigned char*, int, const unsigned char*, int, int, int&);
    using SortFunction = void (*)(int*, int);

    void TransformBufferCPP(
        unsigned char* buf, int len, const unsigned char* key, int keyLen,
        int mode, int& keyIdx)
    {
        if (mode == 0) {
            // Mã hóa: XOR trước, xoay trái 3 bit sau.
            for (int i = 0; i < len; ++i) {
                unsigned char b = buf[i] ^ key[keyIdx];
                buf[i] = static_cast<unsigned char>((b << 3) | (b >> 5));
                if (++keyIdx == keyLen) keyIdx = 0;
            }
        }
        else {
            // Giải mã: xoay phải 3 bit trước, XOR lại sau.
            for (int i = 0; i < len; ++i) {
                unsigned char b = buf[i];
                b = static_cast<unsigned char>((b >> 3) | (b << 5));
                buf[i] = b ^ key[keyIdx];
                if (++keyIdx == keyLen) keyIdx = 0;
            }
        }
    }

    void TransformBufferASM(
        unsigned char* buf, int len, const unsigned char* key, int keyLen,
        int mode, int& keyIdx)
    {
        if (len <= 0) return;

        // Giữ chỉ số khóa qua ranh giới giữa các khối dữ liệu.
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
                    jl enc_next
                    xor edx, edx

                    enc_next :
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
                    jl dec_next
                    xor edx, edx

                    dec_next :
                dec ecx
                    jnz dec_loop
                    mov kIdx, edx
            }
        }
        keyIdx = kIdx;
    }

    int RunFilePipeline(
        const wchar_t* inPath, const wchar_t* outPath,
        const unsigned char* key, int keyLen, int mode, double* elapsedMs,
        BufferTransform transform)
    {
        if (elapsedMs) *elapsedMs = 0.0;
        if (!inPath || !*inPath || !outPath || !*outPath || !key || keyLen <= 0 ||
            (mode != 0 && mode != 1) || _wcsicmp(inPath, outPath) == 0) {
            return -1;
        }

        File input(_wfsopen(inPath, L"rb", _SH_DENYWR), fclose);
        if (!input) return -2;

        std::unique_ptr<unsigned char[]> buffer(new (std::nothrow) unsigned char[CHUNK_SIZE]);
        if (!buffer) return -5;

        File output(_wfsopen(outPath, L"wb", _SH_DENYRW), fclose);
        if (!output) return -3;

        double totalMs = 0.0;
        int keyIdx = 0;
        while (const size_t count = fread(buffer.get(), 1, CHUNK_SIZE, input.get())) {
            const auto start = Clock::now();
            transform(buffer.get(), static_cast<int>(count), key, keyLen, mode, keyIdx);
            totalMs += std::chrono::duration<double, std::milli>(Clock::now() - start).count();

            if (fwrite(buffer.get(), 1, count, output.get()) != count) return -4;
        }

        const bool readFailed = ferror(input.get()) != 0;
        const bool writeFailed = fclose(output.release()) != 0;
        if (readFailed || writeFailed) return -4;

        if (elapsedMs) *elapsedMs = totalMs;
        return 0;
    }

    void BubbleSortCPP(int* arr, int n)
    {
        for (int end = n - 1; end > 0; --end) {
            bool swapped = false;
            for (int i = 0; i < end; ++i) {
                if (arr[i] > arr[i + 1]) {
                    const int first = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = first;
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }

    void BubbleSortASM(int* arr, int n)
    {
        _asm {
            mov esi, arr
            mov ecx, n
            dec ecx                         // ECX = chỉ số cuối của lượt hiện tại

            bubble_pass :
            xor edi, edi                    // EDI = đã đổi chỗ hay chưa
                xor edx, edx                    // EDX = i

                bubble_pair :
            mov eax, [esi + edx * 4]
                mov ebx, [esi + edx * 4 + 4]
                cmp eax, ebx
                jle bubble_next                 // So sánh số nguyên có dấu
                mov[esi + edx * 4], ebx
                mov[esi + edx * 4 + 4], eax
                mov edi, 1

                bubble_next:
            inc edx
                cmp edx, ecx
                jl bubble_pair
                test edi, edi
                jz bubble_done
                dec ecx
                jnz bubble_pass

                bubble_done :
        }
    }

    void ShellSortCPP(int* arr, int n)
    {
        for (int gap = n / 2; gap > 0; gap /= 2) {
            for (int i = gap; i < n; ++i) {
                const int value = arr[i];
                int j = i;
                while (j >= gap && arr[j - gap] > value) {
                    arr[j] = arr[j - gap];
                    j -= gap;
                }
                arr[j] = value;
            }
        }
    }

    void ShellSortASM(int* arr, int n)
    {
        _asm {
            mov esi, arr
            mov edi, n
            shr edi, 1                      // EDI = gap

            shell_gap:
            mov ecx, edi                    // ECX = i

                shell_item :
            mov ebx, [esi + ecx * 4]        // EBX = giá trị cần chèn
                mov edx, ecx                    // EDX = j

                shell_shift :
            cmp edx, edi
                jl shell_insert
                mov eax, edx
                sub eax, edi                    // EAX = j - gap
                mov eax, [esi + eax * 4]        // EAX = arr[j - gap]
                cmp eax, ebx
                jle shell_insert
                mov[esi + edx * 4], eax
                sub edx, edi
                jmp shell_shift

                shell_insert :
            mov[esi + edx * 4], ebx
                inc ecx
                cmp ecx, n
                jl shell_item
                shr edi, 1
                jnz shell_gap
        }
    }

    int RunSort(int* arr, int n, int algoType, double* elapsedMs,
        SortFunction bubbleSort, SortFunction shellSort)
    {
        if (elapsedMs) *elapsedMs = 0.0;
        if (n < 0 || (!arr && n > 0) || (algoType != BUBBLE_SORT && algoType != SHELL_SORT)) {
            return -1;
        }
        if (n < 2) return 0;

        const auto start = Clock::now();
        (algoType == BUBBLE_SORT ? bubbleSort : shellSort)(arr, n);
        if (elapsedMs) *elapsedMs = std::chrono::duration<double, std::milli>(Clock::now() - start).count();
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

    __declspec(dllexport) int __cdecl SortArrayCPP(int* arr, int n, int algoType, double* elapsedMs)
    {
        return RunSort(arr, n, algoType, elapsedMs, BubbleSortCPP, ShellSortCPP);
    }

    __declspec(dllexport) int __cdecl SortArrayASM(int* arr, int n, int algoType, double* elapsedMs)
    {
        return RunSort(arr, n, algoType, elapsedMs, BubbleSortASM, ShellSortASM);
    }

    __declspec(dllexport) int __cdecl BinarySearchASM(const int* arr, int n, int target, double* elapsedMs)
    {
        if (elapsedMs) *elapsedMs = 0.0;
        if (!arr || n <= 0) return -1;

        int index = -1;
        const auto start = Clock::now();
        _asm {
            mov esi, arr
            mov ebx, target
            xor ecx, ecx                    // ECX = đầu khoảng tìm kiếm (bao gồm)
            mov edx, n                      // EDX = cuối khoảng (không bao gồm)

            search_loop :
            cmp ecx, edx
                jge search_check
                mov eax, edx
                sub eax, ecx
                shr eax, 1
                add eax, ecx                    // mid = left + (right - left) / 2
                cmp[esi + eax * 4], ebx
                jl search_right
                mov edx, eax                    // Tìm tiếp bên trái để lấy vị trí đầu tiên
                jmp search_loop

                search_right :
            lea ecx, [eax + 1]
                jmp search_loop

                search_check :
            cmp ecx, n
                jge search_done
                cmp[esi + ecx * 4], ebx
                jne search_done
                mov index, ecx

                search_done :
        }
        if (elapsedMs) *elapsedMs = std::chrono::duration<double, std::milli>(Clock::now() - start).count();
        return index;
    }
}
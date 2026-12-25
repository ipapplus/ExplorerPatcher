#include <windows.h>
#include <shlobj.h>
#include <string>
#include <cstring>
#pragma comment(lib, "shell32.lib")

static bool ArabicUI() { return PRIMARYLANGID(GetUserDefaultUILanguage()) == LANG_ARABIC; }

static void Fail(const wchar_t* ar, const wchar_t* en) {
    MessageBoxW(nullptr, ArabicUI() ? ar : en, L"ExplorerPatcher", MB_OK | MB_ICONERROR);
}

static bool Exists(const std::wstring& p) { return GetFileAttributesW(p.c_str()) != INVALID_FILE_ATTRIBUTES; }

static bool CreateDirs(const std::wstring& dir) {
    size_t pos = 0;
    while (true) {
        pos = dir.find(L'\\', pos);
        std::wstring part = dir.substr(0, pos);
        if (part.size() > 2) CreateDirectoryW(part.c_str(), nullptr);
        if (pos == std::wstring::npos) break;
        pos++;
    }
    return Exists(dir);
}

static std::wstring Utf8ToWide(const char* text, size_t length) {
    int needed = MultiByteToWideChar(CP_UTF8, 0, text, (int)length, nullptr, 0);
    if (needed <= 0) return L"";
    std::wstring wide(needed, L' ');
    MultiByteToWideChar(CP_UTF8, 0, text, (int)length, &wide[0], needed);
    return wide;
}

static unsigned long long PackHash(const unsigned char* data, size_t size) {
    unsigned long long hash = 1469598103934665603ULL;
    for (size_t i = 0; i < size; i++) {
        hash ^= data[i];
        hash *= 1099511628211ULL;
    }
    return hash;
}

static bool WriteFileBytes(const std::wstring& path, const unsigned char* data, size_t size) {
    HANDLE file = CreateFileW(path.c_str(), GENERIC_WRITE, 0, nullptr, CREATE_ALWAYS,
                              FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file == INVALID_HANDLE_VALUE) {
        WIN32_FILE_ATTRIBUTE_DATA attr{};
        return GetFileAttributesExW(path.c_str(), GetFileExInfoStandard, &attr) &&
               attr.nFileSizeLow == size && attr.nFileSizeHigh == 0;
    }
    DWORD written = 0;
    bool ok = WriteFile(file, data, (DWORD)size, &written, nullptr) && written == size;
    CloseHandle(file);
    return ok;
}


static bool HasBundledRuntimes(const std::wstring& dir) {
    const wchar_t* required[] = {
        L"\\ExplorerPatcherArabic.exe", L"\\ExplorerPatcherArabic.dll",
        L"\\ExplorerPatcherArabic.runtimeconfig.json", L"\\coreclr.dll",
        L"\\hostfxr.dll", L"\\hostpolicy.dll", L"\\Microsoft.ui.xaml.dll",
        L"\\Microsoft.WindowsAppRuntime.dll", L"\\resources.pri",
        L"\\App.xbf", L"\\MainWindow.xbf",
    };
    for (const wchar_t* name : required)
        if (!Exists(dir + name)) return false;
    HANDLE file = CreateFileW((dir + L"\\ExplorerPatcherArabic.runtimeconfig.json").c_str(),
                              GENERIC_READ, FILE_SHARE_READ, nullptr, OPEN_EXISTING,
                              FILE_ATTRIBUTE_NORMAL, nullptr);
    if (file == INVALID_HANDLE_VALUE) return false;
    char buf[4096] = {}; DWORD read = 0;
    bool ok = ReadFile(file, buf, sizeof(buf) - 1, &read, nullptr) &&
              strstr(buf, "includedFrameworks") != nullptr;
    CloseHandle(file);
    return ok;
}

static std::wstring ExtractApp() {
    wchar_t local[MAX_PATH];
    if (FAILED(SHGetFolderPathW(nullptr, CSIDL_LOCAL_APPDATA, nullptr, 0, local))) return L"";
    std::wstring dir = std::wstring(local) + L"\\ExplorerPatcherArabic\\app-1.0.1";
    std::wstring exe = dir + L"\\ExplorerPatcherArabic.exe";

    HRSRC res = FindResourceW(nullptr, MAKEINTRESOURCEW(101), RT_RCDATA);
    if (!res) return L"";
    DWORD packSize = SizeofResource(nullptr, res);
    HGLOBAL loaded = LoadResource(nullptr, res);
    const unsigned char* pack = (const unsigned char*)LockResource(loaded);
    if (!pack || packSize < 12 || memcmp(pack, "SBNPACK1", 8) != 0) return L"";

    char stamp[64];
    int stampLength = wsprintfA(stamp, "%lu-%I64u", packSize, PackHash(pack, packSize));
    std::wstring stampPath = dir + L"\\.pack-stamp";
    if (HasBundledRuntimes(dir)) {
        HANDLE stampFile = CreateFileW(stampPath.c_str(), GENERIC_READ, FILE_SHARE_READ,
                                       nullptr, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr);
        if (stampFile != INVALID_HANDLE_VALUE) {
            char existing[64] = {};
            DWORD read = 0;
            ReadFile(stampFile, existing, sizeof(existing) - 1, &read, nullptr);
            CloseHandle(stampFile);
            if (read == (DWORD)stampLength && memcmp(existing, stamp, stampLength) == 0)
                return exe;
        }
    }

    if (!CreateDirs(dir)) return L"";
    unsigned int count;
    memcpy(&count, pack + 8, 4);
    size_t offset = 12;
    for (unsigned int i = 0; i < count; i++) {
        if (offset + 12 > packSize) return L"";
        unsigned int pathLength;
        unsigned long long fileSize;
        memcpy(&pathLength, pack + offset, 4);
        memcpy(&fileSize, pack + offset + 4, 8);
        offset += 12;
        if (pathLength == 0 || pathLength > 512 || offset + pathLength + fileSize > packSize)
            return L"";
        std::wstring relative = Utf8ToWide((const char*)pack + offset, pathLength);
        offset += pathLength;
        if (relative.empty() || relative[0] == L'\\' || relative[0] == L'/' ||
            relative.find(L"..") != std::wstring::npos ||
            relative.find(L':') != std::wstring::npos)
            return L"";
        for (auto& c : relative) if (c == L'/') c = L'\\';
        std::wstring path = dir + L"\\" + relative;
        size_t slash = path.rfind(L'\\');
        if (!CreateDirs(path.substr(0, slash))) return L"";
        if (!WriteFileBytes(path, pack + offset, (size_t)fileSize)) return L"";
        offset += (size_t)fileSize;
    }
    if (!HasBundledRuntimes(dir)) return L"";
    WriteFileBytes(stampPath, (const unsigned char*)stamp, stampLength);
    return exe;
}

int WINAPI wWinMain(HINSTANCE, HINSTANCE, LPWSTR cmdLine, int) {
    std::wstring exe = ExtractApp();
    if (exe.empty()) {
        Fail(L"تعذر تجهيز ملفات التطبيق.", L"Could not prepare the app files.");
        return 1;
    }
    SetEnvironmentVariableW(L"DOTNET_ROOT", nullptr);
    SetEnvironmentVariableW(L"DOTNET_ROOT_X64", nullptr);
    SetEnvironmentVariableW(L"DOTNET_ROOT(x64)", nullptr);
    std::wstring command = L"\"" + exe + L"\"";
    if (cmdLine && *cmdLine) command += L" " + std::wstring(cmdLine);
    STARTUPINFOW si{}; si.cb = sizeof(si); PROCESS_INFORMATION pi{};
    if (!CreateProcessW(nullptr, &command[0], nullptr, nullptr, FALSE, 0, nullptr, nullptr, &si, &pi)) {
        Fail(L"تعذر تشغيل التطبيق.", L"Could not start the app.");
        return 1;
    }
    CloseHandle(pi.hThread); CloseHandle(pi.hProcess);
    return 0;
}

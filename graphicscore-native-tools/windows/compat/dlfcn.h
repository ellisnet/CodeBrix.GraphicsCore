/*
 * compat/dlfcn.h - the four dlfcn.h names ../../linux/coexistence-check.c uses, on Windows
 *
 * The Windows coexistence gate compiles the Linux program unchanged (cl /I compat ...), so the
 * gate's checks are one source on every platform: dlopen -> LoadLibraryA (the full path of the
 * DLL), dlsym -> GetProcAddress (a name the DLL does not export gives NULL), dlerror -> the
 * Windows error code. RTLD_* flags have no Windows meaning (every DLL binds its own imports).
 */
#ifndef CODEBRIX_COMPAT_DLFCN_H
#define CODEBRIX_COMPAT_DLFCN_H

#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <stdio.h>

#define RTLD_LAZY   0x1
#define RTLD_NOW    0x2
#define RTLD_GLOBAL 0x100
#define RTLD_LOCAL  0

static void* dlopen(const char* path, int flags) {
    (void)flags;
    return (void*)LoadLibraryA(path);
}

static void* dlsym(void* handle, const char* name) {
    return (void*)GetProcAddress((HMODULE)handle, name);
}

static const char* dlerror(void) {
    static char message[64];
    snprintf(message, sizeof message, "Windows error %lu", (unsigned long)GetLastError());
    return message;
}

#endif

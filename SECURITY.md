# Security Policy

## Privacy & Local Execution
- DiskLens operates **100% locally** on your machine.
- It collects **zero telemetry**, analytics, or crash uploads, and makes no outbound network requests.

## Deletion Safety Guarantees
- Scanning and marking paths are strictly **non-destructive**.
- `RemovalEngine` validates every target path before execution and unconditionally blocks:
  - Drive roots (`C:\`, `D:\`) and the scanned root directory itself
  - User profile root (`%USERPROFILE%`)
  - Paths outside the scanned root
  - Critical OS directories (`Windows`, `System32`, `SysWOW64`, `WinSxS`, `Program Files`, `ProgramData`, `$Recycle.Bin`, `System Volume Information`)
- The default removal method moves items to the **Windows Recycle Bin**.

## Reporting a Vulnerability
If you discover a safety bypass in `RemovalEngine` or a security issue in DiskLens, please open a private security advisory on GitHub (`rafaelchampion/disklens`) or contact the maintainer before public disclosure.

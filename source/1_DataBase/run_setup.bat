@echo off
color 0A
echo =======================================================
echo     CAI DAT DATABASE CHO HE THONG DIGITAL TWIN
echo =======================================================
echo.
echo Dang tien hanh ket noi den .\SQLEXPRESS va tao CSDL...
echo.

sqlcmd -S .\SQLEXPRESS -E -i "setup.sql"

echo.
echo =======================================================
echo CAI DAT HOAN TAT! BAN CO THE CHAY PROJECT C# DUOC ROI.
echo =======================================================
pause
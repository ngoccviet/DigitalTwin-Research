@echo off
color 0B
echo =======================================================
echo     CAI DAT MOI TRUONG HOC MAY (PYTHON VENV)
echo =======================================================
echo.

echo [1] Dang tao moi truong ao (Virtual Environment)...
python -m venv venv

echo.
echo [2] Dang cap nhat pip (Khuyen nghi)...
venv\Scripts\python.exe -m pip install --upgrade pip

echo.
echo [3] Dang cai dat cac thu vien vao DUNG thu muc venv...
venv\Scripts\python.exe -m pip install -r requirements.txt

echo.
echo =======================================================
echo XONG! Thu vien da duoc cai dat CHINH XAC vao 'venv'.
echo =======================================================
pause
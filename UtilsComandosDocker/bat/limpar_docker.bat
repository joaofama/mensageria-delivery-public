@echo off
echo.
echo [1/5] Parando todos os containers...
FOR /F "tokens=*" %%i IN ('docker ps -aq') DO docker stop %%i

echo.
echo [2/5] Removendo todos os containers...
FOR /F "tokens=*" %%i IN ('docker ps -aq') DO docker rm %%i

echo.
echo [3/5] Removendo todas as imagens...
FOR /F "tokens=*" %%i IN ('docker images -q') DO docker rmi -f %%i

echo.
echo [4/5] Removendo todos os volumes...
FOR /F "tokens=*" %%i IN ('docker volume ls -q') DO docker volume rm %%i

echo.
echo [5/5] Limpeza profunda (Redes e Cache)...
docker network prune -f
docker system prune -a --volumes -f

echo.
echo ##########################################
echo #    LIMPEZA DO DOCKER CONCLUIDA!       #
echo ##########################################
pause
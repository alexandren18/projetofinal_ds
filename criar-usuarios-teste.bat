@echo off
echo ============================================
echo CRIANDO USUARIOS DE TESTE - NourriFast
echo ============================================
echo.

echo [1/7] Criando Gerente...
curl -X POST "http://localhost:5000/api/Auth/register" ^
  -H "Content-Type: application/json" ^
  -d "{\"nome\":\"Admin NourriFast\",\"email\":\"admin@nourrifast.com\",\"senha\":\"Admin@123\",\"telefone\":\"(61) 99999-9999\",\"tipoUsuario\":3}"
echo.
echo.

echo [2/7] Criando Atendente...
curl -X POST "http://localhost:5000/api/Auth/register" ^
  -H "Content-Type: application/json" ^
  -d "{\"nome\":\"Maria Atendente\",\"email\":\"atendente@nourrifast.com\",\"senha\":\"Atendente@123\",\"telefone\":\"(61) 98888-8888\",\"tipoUsuario\":2}"
echo.
echo.

echo [3/7] Criando Cliente 1...
curl -X POST "http://localhost:5000/api/Auth/register" ^
  -H "Content-Type: application/json" ^
  -d "{\"nome\":\"João Silva\",\"email\":\"joao@cliente.com\",\"senha\":\"Cliente@123\",\"telefone\":\"(61) 97777-7777\",\"endereco\":\"Rua das Flores, 123 - Taguatinga\",\"tipoUsuario\":1}"
echo.
echo.

echo [4/7] Criando Cliente 2...
curl -X POST "http://localhost:5000/api/Auth/register" ^
  -H "Content-Type: application/json" ^
  -d "{\"nome\":\"Ana Costa\",\"email\":\"ana@cliente.com\",\"senha\":\"Cliente@123\",\"telefone\":\"(61) 96666-6666\",\"endereco\":\"Av. Central, 456 - Águas Claras\",\"tipoUsuario\":1}"
echo.
echo.

echo [5/7] Fazendo login como admin para criar categorias e produtos...
for /f "tokens=*" %%i in ('curl -s -X POST "http://localhost:5000/api/Auth/login" -H "Content-Type: application/json" -d "{\"email\":\"admin@nourrifast.com\",\"senha\":\"Admin@123\"}" ^| findstr /C:"token"') do set TOKEN_LINE=%%i
for /f "tokens=2 delims=:, " %%a in ("%TOKEN_LINE%") do set TOKEN=%%a
set TOKEN=%TOKEN:"=%
echo Token obtido!
echo.

echo [6/7] Criando Categorias...
curl -X POST "http://localhost:5000/api/Categorias" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Hambúrgueres\",\"descricao\":\"Deliciosos hambúrgueres artesanais\"}"
echo.

curl -X POST "http://localhost:5000/api/Categorias" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Bebidas\",\"descricao\":\"Bebidas geladas e refrescantes\"}"
echo.

curl -X POST "http://localhost:5000/api/Categorias" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Porções\",\"descricao\":\"Porções para compartilhar\"}"
echo.

curl -X POST "http://localhost:5000/api/Categorias" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Sobremesas\",\"descricao\":\"Doces e sobremesas\"}"
echo.
echo.

echo [7/7] Criando Produtos...
curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"X-Bacon Especial\",\"descricao\":\"Hambúrguer 180g, bacon, queijo cheddar, alface, tomate\",\"preco\":28.90,\"categoriaId\":1,\"tempoPreparoMinutos\":15}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"X-Tudo\",\"descricao\":\"Hambúrguer 180g, bacon, queijo, presunto, ovo, salada\",\"preco\":32.90,\"categoriaId\":1,\"tempoPreparoMinutos\":20}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"X-Salada\",\"descricao\":\"Hambúrguer 180g, queijo, alface, tomate, milho\",\"preco\":24.90,\"categoriaId\":1,\"tempoPreparoMinutos\":12}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Coca-Cola 350ml\",\"descricao\":\"Refrigerante gelado\",\"preco\":5.00,\"categoriaId\":2,\"tempoPreparoMinutos\":1}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Suco Natural\",\"descricao\":\"Suco de laranja natural 500ml\",\"preco\":8.00,\"categoriaId\":2,\"tempoPreparoMinutos\":3}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Batata Frita\",\"descricao\":\"Porção grande de batata frita crocante\",\"preco\":18.00,\"categoriaId\":3,\"tempoPreparoMinutos\":10}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Onion Rings\",\"descricao\":\"Anéis de cebola empanados\",\"preco\":16.00,\"categoriaId\":3,\"tempoPreparoMinutos\":8}"
echo.

curl -X POST "http://localhost:5000/api/Produtos" ^
  -H "Content-Type: application/json" ^
  -H "Authorization: Bearer %TOKEN%" ^
  -d "{\"nome\":\"Milk Shake\",\"descricao\":\"Milk shake cremoso (chocolate, morango ou baunilha)\",\"preco\":12.00,\"categoriaId\":4,\"tempoPreparoMinutos\":5}"
echo.

echo.
echo ============================================
echo CONCLUIDO!
echo ============================================
echo.
echo Usuarios criados com sucesso!
echo.
echo Acesse: USUARIOS_TESTE.md para ver as credenciais
echo.
pause

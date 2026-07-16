# AndroidServer.Benchmark

API desenvolvida em .NET para medir o desempenho de um dispositivo Android antigo executando Debian por meio do PRoot.

Este projeto faz parte de uma série de laboratórios sobre o reaproveitamento de dispositivos Android como servidores para desenvolvimento, testes e execução de aplicações modernas.

## Objetivo

O objetivo inicial é criar uma API simples e padronizada para medir:

* tempo de resposta;
* quantidade de requisições por segundo;
* consumo de CPU;
* consumo de memória;
* comportamento sob diferentes tipos de carga;
* estabilidade da aplicação durante a execução.

Nesta primeira etapa, os testes serão executados somente no Android.

Os resultados obtidos servirão como linha de base para comparações futuras com outros ambientes, como um notebook executando Linux nativo.

## Ambiente inicial

A aplicação será executada no seguinte ambiente:

```text
Android
└── Termux
    └── Debian via PRoot
        └── .NET
            └── ASP.NET Core Minimal API
```

O computador de desenvolvimento será utilizado para:

* desenvolver a aplicação;
* publicar a API;
* enviar os arquivos para o Android;
* gerar a carga HTTP;
* armazenar os resultados dos testes.

## Tecnologias utilizadas

* .NET
* ASP.NET Core
* C#
* Minimal API
* Debian
* PRoot
* Termux
* Linux
* Git
* GitHub
* curl
* wrk

## Estrutura da solução

```text
AndroidServer.Benchmark/
├── AndroidServer.Benchmark.sln
├── README.md
├── .gitignore
└── AndroidServer.Benchmark.Api/
    ├── AndroidServer.Benchmark.Api.csproj
    ├── Program.cs
    └── Properties/
```

## Endpoints

### Informações do ambiente

```http
GET /
```

Retorna informações básicas sobre a aplicação e o ambiente de execução.

Exemplo:

```json
{
  "application": "AndroidServer.Benchmark.Api",
  "status": "running",
  "machine": "localhost",
  "framework": ".NET",
  "operatingSystem": "Debian GNU/Linux",
  "architecture": "Arm64",
  "processors": 8
}
```

### Health check

```http
GET /health
```

Endpoint simples utilizado para medir o desempenho básico do servidor HTTP.

### Processamento leve

```http
GET /benchmark/light
```

Executa uma pequena operação matemática para representar uma carga de processamento leve.

### Processamento de CPU

```http
GET /benchmark/cpu
```

Executa uma quantidade maior de operações matemáticas para observar o desempenho do processador.

### Cálculo de hash

```http
GET /benchmark/hash
```

Executa repetidamente cálculos SHA-256 para representar uma carga computacional.

### Teste de memória

```http
GET /benchmark/memory
```

Cria e percorre uma coleção de valores para observar alocação e processamento de memória.

## Executando localmente

Entre na pasta do projeto:

```bash
cd AndroidServer.Benchmark.Api
```

Execute a aplicação:

```bash
dotnet run --urls http://0.0.0.0:5000
```

Teste o endpoint principal:

```bash
curl http://localhost:5000/
```

Teste o health check:

```bash
curl http://localhost:5000/health
```

Teste o processamento de CPU:

```bash
curl http://localhost:5000/benchmark/cpu
```

## Publicação

Para gerar uma versão Release:

```bash
cd AndroidServer.Benchmark.Api

dotnet publish \
  -c Release \
  -o ./publish
```

A aplicação publicada poderá ser executada com:

```bash
cd publish

dotnet AndroidServer.Benchmark.Api.dll \
  --urls http://0.0.0.0:5000
```

## Envio para o Android

Compacte os arquivos publicados:

```bash
tar -czf AndroidServer.Benchmark.Api.tar.gz \
  -C publish .
```

Envie para o Android utilizando SSH:

```bash
scp -P 2222 \
  AndroidServer.Benchmark.Api.tar.gz \
  luiz@192.168.2.5:/home/luiz/
```

No Android, extraia os arquivos:

```bash
mkdir -p ~/apps/android-benchmark

tar -xzf ~/AndroidServer.Benchmark.Api.tar.gz \
  -C ~/apps/android-benchmark
```

Execute a API:

```bash
cd ~/apps/android-benchmark

dotnet AndroidServer.Benchmark.Api.dll \
  --urls http://0.0.0.0:5000
```

## Teste pela rede

Em outro computador conectado à mesma rede:

```bash
curl http://192.168.2.5:5000/health
```

O endereço IP deverá ser substituído pelo endereço atual do dispositivo Android.

## Testes de carga

Os testes de carga serão executados a partir de outro computador para evitar que a ferramenta de benchmark dispute recursos com a API no Android.

### Baixa concorrência

```bash
wrk \
  -t1 \
  -c1 \
  -d30s \
  --latency \
  http://192.168.2.5:5000/health
```

### Concorrência moderada

```bash
wrk \
  -t2 \
  -c10 \
  -d30s \
  --latency \
  http://192.168.2.5:5000/health
```

### Concorrência maior

```bash
wrk \
  -t4 \
  -c50 \
  -d30s \
  --latency \
  http://192.168.2.5:5000/health
```

## Matriz inicial de testes

| Teste | Endpoint            | Threads | Conexões |     Duração |
| ----- | ------------------- | ------: | -------: | ----------: |
| T01   | `/health`           |       1 |        1 | 30 segundos |
| T02   | `/health`           |       2 |       10 | 30 segundos |
| T03   | `/health`           |       4 |       50 | 30 segundos |
| T04   | `/benchmark/light`  |       1 |        1 | 30 segundos |
| T05   | `/benchmark/cpu`    |       1 |        1 | 30 segundos |
| T06   | `/benchmark/hash`   |       1 |        1 | 30 segundos |
| T07   | `/benchmark/memory` |       1 |        1 | 30 segundos |

Cada teste deverá ser executado três vezes para reduzir a influência de variações pontuais.

## Métricas coletadas

Os testes deverão registrar:

* requisições por segundo;
* latência média;
* latência máxima;
* percentis de latência;
* quantidade de requisições com erro;
* consumo médio de CPU;
* pico de CPU;
* consumo inicial de memória;
* pico de memória;
* temperatura inicial;
* temperatura final.

## Resultados

Os resultados serão adicionados ao repositório após a execução dos primeiros testes.

Estrutura planejada:

```text
results/
└── android/
    ├── environment.txt
    ├── health-c1.txt
    ├── health-c10.txt
    ├── health-c50.txt
    ├── cpu-c1.txt
    ├── hash-c1.txt
    ├── memory-c1.txt
    └── resources.csv
```

## Limitações

Os resultados deste laboratório não representam o desempenho de um servidor Linux nativo.

A aplicação é executada em Debian por meio do PRoot dentro do Android, o que pode introduzir limitações relacionadas a:

* acesso ao sistema operacional;
* gerenciamento de processos;
* monitoramento de recursos;
* desempenho do sistema de arquivos;
* consumo adicional de memória;
* ferramentas de diagnóstico;
* controle térmico do dispositivo.

Os resultados devem ser interpretados como uma análise prática desse ambiente específico.

## Próximas etapas

* executar os primeiros testes no Android;
* registrar CPU, memória, latência e temperatura;
* publicar os resultados;
* adicionar persistência com SQLite;
* repetir os testes com operações CRUD;
* executar a mesma API em Linux nativo;
* comparar Android com Linux nativo;
* comparar PRoot com outras abordagens.

## Série Android Server Lab

Este projeto faz parte da série:

```text
LAB #01 — Transformando um Android antigo em servidor

LAB #02 — Instalando Debian e executando .NET com PRoot

LAB #03 — Criando uma API para medir desempenho

LAB #04 — Persistência e operações CRUD

LAB #05 — Deploy e execução como serviço

LAB #06 — SQLite

LAB #07 — PostgreSQL

LAB #08 — Python

LAB #09 — Ferramentas de IA

LAB #10 — Agentes

LAB #11 — Benchmark e estabilidade

LAB #12 — PRoot versus UserLAnd versus Linux nativo

LAB #13 — Vale a pena utilizar um Android como servidor doméstico?
```

## Status

Projeto em desenvolvimento.

A primeira versão será utilizada para estabelecer uma linha de base de desempenho do Android executando uma API ASP.NET Core.

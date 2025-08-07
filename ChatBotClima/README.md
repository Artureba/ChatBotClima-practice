# ChatBot Clima

Um chatbot inteligente que fornece informações sobre clima e notícias com extração avançada de cidades e tópicos.

## Funcionalidades

### 🌤️ Consulta de Clima
- Extração inteligente de nomes de cidades
- Suporte a cidades com nomes compostos (ex: "São Paulo", "Belo Horizonte")
- **Limpeza automática de pontuação** (?, !, ., etc.)
- Base de dados de cidades brasileiras principais
- Mensagens de exemplo:
  - "Como está o clima em São Paulo?"
  - "Quero saber o tempo em Belo Horizonte"
  - "Clima em Rio de Janeiro"

### 📰 Consulta de Notícias
- Extração inteligente de tópicos
- Suporte a tópicos compostos
- **Limpeza automática de pontuação**
- Base de dados de tópicos comuns
- **Formatação HTML melhorada** com links clicáveis
- Mensagens de exemplo:
  - "Quero notícias sobre tecnologia"
  - "Notícias sobre política brasileira"
  - "Me fale sobre economia"

## Configuração

### 1. Configuração das APIs

Para usar este projeto, você precisa configurar suas chaves de API:

1. Copie o arquivo `appsettings.example.json` para `appsettings.json`
2. Substitua `SUA_CHAVE_API_AQUI` pelas suas chaves reais:

```json
{
  "OpenWeatherMap": {
    "ApiKey": "sua_chave_openweathermap_aqui"
  },
  "NewsApi": {
    "ApiKey": "sua_chave_newsapi_aqui"
  }
}
```

### 2. Obtenção das Chaves de API

- **OpenWeatherMap**: Registre-se em [OpenWeatherMap](https://openweathermap.org/api) para obter uma chave gratuita
- **NewsAPI**: Registre-se em [NewsAPI](https://newsapi.org/) para obter uma chave gratuita

### 3. Segurança

⚠️ **IMPORTANTE**: 
- Nunca commite o arquivo `appsettings.json` com suas chaves reais
- O arquivo `appsettings.json` está no `.gitignore` para proteger suas informações
- Use sempre o `appsettings.example.json` como template

## Executando o Projeto

```bash
dotnet restore
dotnet run
```

## Melhorias Implementadas

### 🔍 Extração Inteligente de Cidades
- **Antes**: Pegava apenas a última palavra da mensagem
- **Agora**: 
  - Remove palavras comuns (artigos, preposições, etc.)
  - Suporta cidades com nomes compostos
  - **Limpeza automática de pontuação**
  - Base de dados de cidades brasileiras principais
  - Fallback para a última palavra se não encontrar cidade válida

### 📝 Extração Inteligente de Tópicos
- **Antes**: Usava a mesma lógica de cidades
- **Agora**:
  - Remove palavras relacionadas ao clima
  - Suporta tópicos compostos
  - **Limpeza automática de pontuação**
  - Base de dados de tópicos comuns
  - Fallback para "Brasil" se não encontrar tópico válido

### 🎨 Formatação HTML Melhorada
- **Antes**: Quebras de linha não funcionavam no chat
- **Agora**:
  - Uso de `<br>` para quebras de linha
  - Links clicáveis para notícias
  - Formatação em negrito para títulos
  - Melhor espaçamento e legibilidade

### 🧹 Limpeza de Pontuação
- **Problema resolvido**: "Como está o clima em São Paulo?" não funcionava
- **Solução**: Regex que remove pontuação mantendo acentos
- **Caracteres removidos**: `! ? . , ; : " ' ( ) [ ] { } @ # $ % ^ & * + = | \ / < > ~`
- **Caracteres mantidos**: Letras, números, espaços e acentos

### 🗃️ Cidades Suportadas
O sistema inclui as principais cidades dos estados:
- **SP**: São Paulo, Campinas, Santos, Guarulhos, etc.
- **RJ**: Rio de Janeiro, Niterói, Petrópolis, etc.
- **MG**: Belo Horizonte, Uberlândia, Contagem, etc.
- **RS**: Porto Alegre, Caxias do Sul, Pelotas, etc.
- **PR**: Curitiba, Londrina, Maringá, etc.
- **SC**: Florianópolis, Joinville, Blumenau, etc.
- **BA**: Salvador, Feira de Santana, Vitória da Conquista, etc.
- **CE**: Fortaleza, Caucaia, Juazeiro do Norte, etc.
- **PE**: Recife, Jaboatão dos Guararapes, Olinda, etc.
- **GO**: Goiânia, Aparecida de Goiânia, Anápolis, etc.

## Estrutura do Projeto

- `Controllers/`: Controladores da aplicação
- `Models/`: Modelos de dados
- `Services/`: Serviços para APIs externas e extração de dados
- `Views/`: Views da aplicação

## Tecnologias Utilizadas

- ASP.NET Core 8.0
- C#
- HTML/CSS/JavaScript
- Bootstrap 
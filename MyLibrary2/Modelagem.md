# Modelagem

### 1. Entidades Principais (Tabelas)

Precisaremos de três tabelas principais para resolver a relação de "muitos para muitos" (um livro pode ter várias categorias, e uma categoria pode ter vários livros).

- **`Book` (Livro):** Armazena os metadados vindos da API e as informações exclusivas do usuário (status, nota, capa alterada).
- **`Category` (Categoria):** Armazena as categorias personalizadas criadas pelo usuário.
- **`Book_Category` (Livro_Categoria):** A tabela de associação (junction table) que liga os livros às suas respectivas categorias.

---

### 2. Esquema do Banco de Dados (SQLite)

Abaixo estão os scripts de criação das tabelas (DDL) com os tipos de dados e restrições (constraints) adequados para o SQLite:

```sql
-- Tabela de Livros
CREATE TABLE Book (
    id TEXT PRIMARY KEY,             -- Recomendo usar o 'id' do volume do Google Books (ex: "zyTCAlFPjgYC")
    isbn TEXT,                       -- ISBN 10 ou 13
    title TEXT NOT NULL,
    author TEXT,                     -- Pode ser uma string separada por vírgulas ou JSON array
    publisher TEXT,
    published_year INTEGER,
    page_count INTEGER,
    synopsis TEXT,
    cover_url TEXT,                  -- URL da imagem da API ou caminho de uma imagem local salva pelo usuário
    status TEXT DEFAULT 'QUERO_LER', -- Estados: QUERO_LER, LENDO, LIDO, PAUSADO
    rating INTEGER,                  -- Nota de 1 a 10
    added_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    
    -- Validações a nível de banco de dados
    CONSTRAINT chk_status CHECK (status IN ('QUERO_LER', 'LENDO', 'LIDO', 'PAUSADO')),
    CONSTRAINT chk_rating CHECK (rating >= 1 AND rating <= 10)
);

-- Tabela de Categorias
CREATE TABLE Category (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE,       -- UNIQUE para evitar categorias com nomes duplicados
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- Tabela de Relacionamento (Muitos para Muitos)
CREATE TABLE Book_Category (
    book_id TEXT NOT NULL,
    category_id INTEGER NOT NULL,
    
    PRIMARY KEY (book_id, category_id),
    FOREIGN KEY (book_id) REFERENCES Book(id) ON DELETE CASCADE,
    FOREIGN KEY (category_id) REFERENCES Category(id) ON DELETE CASCADE
);
```

### 3. Como o Modelo Atende aos meus Requisitos

- **A Categoria "Sem categoria":** Você não precisa (e nem deve) criar uma categoria física chamada "Sem categoria" no banco de dados. Para exibir a aba "Sem categoria", basta fazer uma consulta (query) buscando todos os livros cujo `id` não exista na tabela `Book_Category`.
- **Livro em Múltiplas Categorias:** A tabela `Book_Category` permite que você insira o mesmo `book_id` associado a diferentes `category_id`. Se você quiser os livros da categoria de ID 2, fará um `JOIN` entre as tabelas.
- **Livros Relacionados (Por autor, editora, etc.):** * *Localmente:* Você pode fazer uma consulta simples na tabela `Book` (`SELECT * FROM Book WHERE author LIKE '%Nome do Autor%'`).
    - *Na Nuvem:* Pode fazer uma nova chamada na API do Google Books usando parâmetros específicos (ex: `?q=inauthor:"Nome do Autor"`).
- **Ações em Massa (Batch Actions):** Quando o usuário selecionar vários livros para adicionar a uma categoria, seu app fará um loop (ou uma transação em lote) inserindo vários pares de `(book_id, category_id)` na tabela `Book_Category`.
- **Metadados Editáveis:** Como os dados vêm da API do Google, mas são copiados para a tabela `Book` no momento de "Adicionar à biblioteca", qualquer edição feita pelo usuário (como mudar o ano de publicação ou a URL da capa) alterará apenas o registro local no SQLite, sem depender da API a partir desse ponto.
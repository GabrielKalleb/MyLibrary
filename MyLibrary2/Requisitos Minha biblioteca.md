# Requisitos Minha biblioteca

Estante

No topo da tela no nome “estante”, com quantidade, pequeno, ao lado, e ao lado disso uma lupa para pesquisar livros na categoria atual, ao lado disso botão de filtro pra filtrar na categoria atual. 

Abaixo do título e das opções de cabeçalho estarão as abas de categorias que terão rolagem horizontal, no final da barra de rolagem horizontal terá um botão “+” para adicionar uma nova categoria e clicando sobre uma categoria ela abrirá a tela da mesma, clicando e segurando sobre ela, aparecerá duas opções, “editar” para editar nome, e “deletar” para deletar a categoria.

Haverá uma categoria padrão chamada “Sem categoria, e ela só irá aparecer se houver livros sem nenhuma categoria. Um livro pode estar em várias categorias ao mesmo tempo, e aparecerá na aba de cada categoria a qual pertença. Dentro da aba de uma categoria posso selecionar um ou vários livros e adiciona-los a uma categoria ou remove-los de uma categoria.

A área onde os livros da categoria estarão é uma rolagem vertical e grid.

Clicando e segurando sobre um livro poderá ser definido as categorias a qual esse livro faz parte (em formato de check box), o status do livro ( Quero ler, lendo, lido, pausado) e a opção de remover o livro da biblioteca.

Apenas clicando sobre o livro será aberto a tela daquele livro, onde também poderá ser editado categorias, status, remoção, e além disso informações como sinopse, alterar capa, metadados (editora, autor, ano de publicação, isbn, número de páginas, minha avaliação pessoal (nota de 1 a 10),  todas essas informações de metadados podem ser editadas, mas vem por padrão da api quando o livro é adicionado na biblioteca.

na parte inferior das informações de um livro irá mostrar livros relacionados em algumas abas, “Por autor”, “por editora”, “por categoria”

Navegar

Na parte superior da tela de “navegar” terá o título “Navegar” e ao lado dele um botão de pesquisa, que ao clicar mostra a barra de pesquisa.

A pesquisa pode ser feita por ISBN, Título, Autor, Palavras chave…

Abaixo a área de pesquisa será exibido o grid com todos os livros resultado da pesquisa, é uma rolagem vertical.

Clicando uma vez sobre o livro abrirá a tela do livro com as informações do mesmo (metadados vindos da api, incluindo uma imagem padrão que também vem da api) e as opções de adicionar a categorias ou simplesmente adicionar a biblioteca (dessa forma ele entra na categoria padrão “sem categoria”)

Clicando e segurando sobre um livro abre popup de opções como adicionar livro a biblioteca.

A busca é feita via api openlibrary e pode ser pesquisado por ISBN, Título, Autor, Palavras chave…

O banco de dados será sqlite e as infromações de capa e metadados serão salvos localmente a partir das informações recebidas da api openlibrary.
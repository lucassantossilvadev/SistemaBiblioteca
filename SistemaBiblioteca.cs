using System;
using System.Collections.Generic;

// ============================================================
//   SISTEMA DE BIBLIOTECA VHS 
// ============================================================

class SistemaBiblioteca
{
    // -------------------------------------------------------
    // 1. VETOR - Nomes dos livros (tamanho ampliado para 200)
    // -------------------------------------------------------
    static string[] nomesLivros = new string[200];
    static int totalLivros = 0;

    // -------------------------------------------------------
    // 2. FILA - Leitores aguardando um livro específico
    // -------------------------------------------------------
    static Queue<string> filaEspera = new Queue<string>();

    // -------------------------------------------------------
    // 3. PILHA - Histórico das devoluções recentes
    // -------------------------------------------------------
    static Stack<string> historicoDevoluções = new Stack<string>();

    // -------------------------------------------------------
    // 4. MATRIZ - Estoque de livros (título, autor, qtd, gênero)
    //    Coluna 0 = Título | 1 = Autor | 2 = Quantidade | 3 = Gênero
    // -------------------------------------------------------
    static string[,] estoque = new string[200, 4];
    static int totalEstoque = 0;

    // -------------------------------------------------------
    // 5. LISTA DE SUGESTÕES - Feedbacks dos leitores
    // -------------------------------------------------------
    static List<string> sugestoes = new List<string>();

    // -------------------------------------------------------
    // 6. LISTA DE EMPRÉSTIMOS ATIVOS - [leitor, título, data]
    // -------------------------------------------------------
    static List<string[]> emprestimos = new List<string[]>();

    // ============================================================
    //   MÉTODO PRINCIPAL
    // ============================================================
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        InicializarDados();

        bool continuar = true;
        while (continuar)
        {
            Console.Clear();
            MostrarMenu();
            Console.Write("\n  Escolha uma opcao: ");
            string opcao = Console.ReadLine()?.Trim();

            Console.Clear();

            switch (opcao)
            {
                case "1": BuscarLivroPorNome(); break;
                case "2": BuscarPorGenero(); break;
                case "3": AlugarLivro(); break;
                case "4": DevolverLivro(); break;
                case "5": MostrarEmprestimosAtivos(); break;
                case "6": MostrarFilaEspera(); break;
                case "7": MostrarHistoricoDevoluções(); break;
                case "8": MostrarEstoque(); break;
                case "9": OrdenarEExibir(); break;
                case "10": SugerirLivro(); break;
                case "11": MostrarSugestoes(); break;
                case "0": continuar = false; break;
                default:
                    Aviso("Opcao invalida! Tente novamente.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\n  Pressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }
        }

        Console.Clear();
        Cabecalho("ATE LOGO!");
        Console.WriteLine("  Obrigado por usar o Sistema de Biblioteca.\n");
    }

    // ============================================================
    //   DADOS INICIAIS 
    // ============================================================
    static void InicializarDados()
    {
        // ── FANTASIA (9 títulos) ────────────────────────────────
        AdicionarEstoque("O Senhor dos Aneis", "J.R.R. Tolkien", "2", "Fantasia");
        AdicionarEstoque("Harry Potter", "J.K. Rowling", "5", "Fantasia");
        AdicionarEstoque("As Cronicas de Narnia", "C.S. Lewis", "3", "Fantasia");
        AdicionarEstoque("O Hobbit", "J.R.R. Tolkien", "3", "Fantasia");
        AdicionarEstoque("A Guerra dos Tronos", "George R.R. Martin", "2", "Fantasia");
        AdicionarEstoque("O Nome do Vento", "Patrick Rothfuss", "2", "Fantasia");
        AdicionarEstoque("Eragon", "Christopher Paolini", "2", "Fantasia");
        AdicionarEstoque("Percy Jackson e o Ladrao de Raios", "Rick Riordan", "3", "Fantasia");
        AdicionarEstoque("A Roda do Tempo", "Robert Jordan", "1", "Fantasia");

        // ── ROMANCE (9 títulos) ─────────────────────────────────
        AdicionarEstoque("Dom Casmurro", "Machado de Assis", "3", "Romance");
        AdicionarEstoque("Orgulho e Preconceito", "Jane Austen", "2", "Romance");
        AdicionarEstoque("A Culpa e das Estrelas", "John Green", "4", "Romance");
        AdicionarEstoque("Cem Anos de Solidao", "Gabriel Garcia Marquez", "2", "Romance");
        AdicionarEstoque("O Grande Gatsby", "F. Scott Fitzgerald", "2", "Romance");
        AdicionarEstoque("Anna Karenina", "Leon Tolstoi", "1", "Romance");
        AdicionarEstoque("O Morro dos Ventos Uivantes", "Emily Bronte", "2", "Romance");
        AdicionarEstoque("Madame Bovary", "Gustave Flaubert", "1", "Romance");
        AdicionarEstoque("Romeu e Julieta", "William Shakespeare", "3", "Romance");

        // ── TERROR (7 títulos) ──────────────────────────────────
        AdicionarEstoque("It - A Coisa", "Stephen King", "3", "Terror");
        AdicionarEstoque("Dracula", "Bram Stoker", "2", "Terror");
        AdicionarEstoque("O Iluminado", "Stephen King", "1", "Terror");
        AdicionarEstoque("Frankenstein", "Mary Shelley", "2", "Terror");
        AdicionarEstoque("O Medico e o Monstro", "Robert Louis Stevenson", "2", "Terror");
        AdicionarEstoque("Cemiterio", "Stephen King", "2", "Terror");
        AdicionarEstoque("O Exorcista", "William Peter Blatty", "1", "Terror");

        // ── FICÇÃO CIENTÍFICA (9 títulos) ───────────────────────
        AdicionarEstoque("1984", "George Orwell", "1", "Ficcao Cientifica");
        AdicionarEstoque("Admiravel Mundo Novo", "Aldous Huxley", "2", "Ficcao Cientifica");
        AdicionarEstoque("Duna", "Frank Herbert", "3", "Ficcao Cientifica");
        AdicionarEstoque("Fahrenheit 451", "Ray Bradbury", "2", "Ficcao Cientifica");
        AdicionarEstoque("Fundacao", "Isaac Asimov", "2", "Ficcao Cientifica");
        AdicionarEstoque("O Guia do Mochileiro das Galaxias", "Douglas Adams", "3", "Ficcao Cientifica");
        AdicionarEstoque("Jogos Vorazes", "Suzanne Collins", "3", "Ficcao Cientifica");
        AdicionarEstoque("Neuromancer", "William Gibson", "1", "Ficcao Cientifica");
        AdicionarEstoque("O Jogo de Ender", "Orson Scott Card", "2", "Ficcao Cientifica");

        // ── INFANTIL (7 títulos) ────────────────────────────────
        AdicionarEstoque("O Pequeno Principe", "Antoine de Saint-Exupery", "4", "Infantil");
        AdicionarEstoque("Alice no Pais das Maravilhas", "Lewis Carroll", "3", "Infantil");
        AdicionarEstoque("Matilda", "Roald Dahl", "3", "Infantil");
        AdicionarEstoque("Charlie e a Fabrica de Chocolate", "Roald Dahl", "3", "Infantil");
        AdicionarEstoque("O Leao a Feiticeira e o Guarda Roupa", "C.S. Lewis", "2", "Infantil");
        AdicionarEstoque("Diario de um Banana", "Jeff Kinney", "4", "Infantil");
        AdicionarEstoque("Peter Pan", "J.M. Barrie", "2", "Infantil");

        // ── JUVENIL (5 títulos) ─────────────────────────────────
        AdicionarEstoque("Crepusculo", "Stephenie Meyer", "3", "Juvenil");
        AdicionarEstoque("Divergente", "Veronica Roth", "2", "Juvenil");
        AdicionarEstoque("A Menina que Roubava Livros", "Markus Zusak", "3", "Juvenil");
        AdicionarEstoque("O Diario de Anne Frank", "Anne Frank", "2", "Juvenil");
        AdicionarEstoque("O Menino do Pijama Listrado", "John Boyne", "3", "Juvenil");

        // ── LITERATURA BRASILEIRA (10 títulos) ──────────────────
        AdicionarEstoque("Memorias Postumas de Bras Cubas", "Machado de Assis", "2", "Literatura Brasileira");
        AdicionarEstoque("Grande Sertao Veredas", "Joao Guimaraes Rosa", "1", "Literatura Brasileira");
        AdicionarEstoque("O Cortico", "Aluisio Azevedo", "2", "Literatura Brasileira");
        AdicionarEstoque("Vidas Secas", "Graciliano Ramos", "2", "Literatura Brasileira");
        AdicionarEstoque("Capitaes da Areia", "Jorge Amado", "3", "Literatura Brasileira");
        AdicionarEstoque("Gabriela Cravo e Canela", "Jorge Amado", "2", "Literatura Brasileira");
        AdicionarEstoque("A Hora da Estrela", "Clarice Lispector", "2", "Literatura Brasileira");
        AdicionarEstoque("Macunaima", "Mario de Andrade", "1", "Literatura Brasileira");
        AdicionarEstoque("Iracema", "Jose de Alencar", "2", "Literatura Brasileira");
        AdicionarEstoque("O Alquimista", "Paulo Coelho", "4", "Literatura Brasileira");

        // ── CLÁSSICOS (10 títulos) ──────────────────────────────
        AdicionarEstoque("Crime e Castigo", "Fiodor Dostoievski", "2", "Classicos");
        AdicionarEstoque("Dom Quixote", "Miguel de Cervantes", "1", "Classicos");
        AdicionarEstoque("O Conde de Monte Cristo", "Alexandre Dumas", "2", "Classicos");
        AdicionarEstoque("Os Tres Mosqueteiros", "Alexandre Dumas", "3", "Classicos");
        AdicionarEstoque("Guerra e Paz", "Leon Tolstoi", "1", "Classicos");
        AdicionarEstoque("O Velho e o Mar", "Ernest Hemingway", "2", "Classicos");
        AdicionarEstoque("A Revolucao dos Bichos", "George Orwell", "3", "Classicos");
        AdicionarEstoque("O Apanhador no Campo de Centeio", "J.D. Salinger", "2", "Classicos");
        AdicionarEstoque("O Processo", "Franz Kafka", "2", "Classicos");
        AdicionarEstoque("Moby Dick", "Herman Melville", "1", "Classicos");

        // ── MISTÉRIO / POLICIAL (8 títulos) ─────────────────────
        AdicionarEstoque("O Assassinato no Expresso do Oriente", "Agatha Christie", "3", "Misterio");
        AdicionarEstoque("E Nao Sobrou Nenhum", "Agatha Christie", "2", "Misterio");
        AdicionarEstoque("O Codigo Da Vinci", "Dan Brown", "4", "Misterio");
        AdicionarEstoque("Anjos e Demonios", "Dan Brown", "3", "Misterio");
        AdicionarEstoque("O Nome da Rosa", "Umberto Eco", "2", "Misterio");
        AdicionarEstoque("Colecao Sherlock Holmes", "Arthur Conan Doyle", "3", "Misterio");
        AdicionarEstoque("O Silencio dos Inocentes", "Thomas Harris", "2", "Misterio");
        AdicionarEstoque("Garota Exemplar", "Gillian Flynn", "2", "Misterio");

        // ── AVENTURA (8 títulos) ────────────────────────────────
        AdicionarEstoque("Vinte Mil Leguas Submarinas", "Jules Verne", "2", "Aventura");
        AdicionarEstoque("Viagem ao Centro da Terra", "Jules Verne", "2", "Aventura");
        AdicionarEstoque("A Volta ao Mundo em 80 Dias", "Jules Verne", "3", "Aventura");
        AdicionarEstoque("Robinson Crusoe", "Daniel Defoe", "2", "Aventura");
        AdicionarEstoque("O Tesouro da Ilha", "Robert Louis Stevenson", "2", "Aventura");
        AdicionarEstoque("Os Miseraveis", "Victor Hugo", "1", "Aventura");
        AdicionarEstoque("As Aventuras de Tom Sawyer", "Mark Twain", "2", "Aventura");
        AdicionarEstoque("O Ultimo dos Moicanos", "James Fenimore Cooper", "1", "Aventura");

        // ── AUTOAJUDA (5 títulos) ───────────────────────────────
        AdicionarEstoque("O Poder do Habito", "Charles Duhigg", "3", "Autoajuda");
        AdicionarEstoque("Pai Rico Pai Pobre", "Robert Kiyosaki", "4", "Autoajuda");
        AdicionarEstoque("Como Fazer Amigos e Influenciar Pessoas", "Dale Carnegie", "3", "Autoajuda");
        AdicionarEstoque("O Homem em Busca de Sentido", "Viktor Frankl", "2", "Autoajuda");
        AdicionarEstoque("Sapiens", "Yuval Noah Harari", "3", "Autoajuda");

        // ── BIOGRAFIA (5 títulos) ───────────────────────────────
        AdicionarEstoque("Steve Jobs", "Walter Isaacson", "2", "Biografia");
        AdicionarEstoque("Eu Sou Malala", "Malala Yousafzai", "3", "Biografia");
        AdicionarEstoque("Longa Caminhada ate a Liberdade", "Nelson Mandela", "2", "Biografia");
        AdicionarEstoque("Leonardo da Vinci", "Walter Isaacson", "2", "Biografia");
        AdicionarEstoque("A Historia de Malcolm X", "Malcolm X", "1", "Biografia");

        // ── FILOSOFIA (5 títulos) ───────────────────────────────
        AdicionarEstoque("A Republica", "Platao", "2", "Filosofia");
        AdicionarEstoque("Assim Falou Zaratustra", "Friedrich Nietzsche", "2", "Filosofia");
        AdicionarEstoque("Meditacoes", "Marco Aurelio", "3", "Filosofia");
        AdicionarEstoque("O Ser e o Nada", "Jean-Paul Sartre", "1", "Filosofia");
        AdicionarEstoque("Critica da Razao Pura", "Immanuel Kant", "1", "Filosofia");

        // ── POESIA (4 títulos) ──────────────────────────────────
        AdicionarEstoque("Os Lusiadas", "Luis de Camoes", "2", "Poesia");
        AdicionarEstoque("Divina Comedia", "Dante Alighieri", "2", "Poesia");
        AdicionarEstoque("Odisseia", "Homero", "2", "Poesia");
        AdicionarEstoque("Iliada", "Homero", "2", "Poesia");

        // Sincroniza o vetor de nomes com a matriz
        for (int i = 0; i < totalEstoque; i++)
            AdicionarLivro(estoque[i, 0]);
    }

    // ============================================================
    //   MENU PRINCIPAL  ← CORRIGIDO para bater com o switch
    // ============================================================
    static void MostrarMenu()
    {
        Console.WriteLine("  +===========================================+");
        Console.WriteLine("  |        SISTEMA DE BIBLIOTECA VHS          |");
        Console.WriteLine("  +===========================================+");
        Console.WriteLine("  |  CONSULTAS                                |");
        Console.WriteLine("  |   1. Buscar livro por nome                |");
        Console.WriteLine("  |   2. Buscar livros por genero             |");
        Console.WriteLine("  +-------------------------------------------+");
        Console.WriteLine("  |  EMPRESTIMOS                              |");
        Console.WriteLine("  |   3. Alugar livro                         |");
        Console.WriteLine("  |   4. Devolver livro                       |");
        Console.WriteLine("  |   5. Ver emprestimos ativos               |");
        Console.WriteLine("  |   6. Ver fila de espera                   |");
        Console.WriteLine("  |   7. Historico de devolucoes              |");
        Console.WriteLine("  +-------------------------------------------+");
        Console.WriteLine("  |  ESTOQUE & OUTRAS                         |");
        Console.WriteLine("  |   8. Ver estoque completo                 |");
        Console.WriteLine("  |   9. Ordenar e exibir livros              |");
        Console.WriteLine("  |  10. Sugerir um livro                     |");
        Console.WriteLine("  |  11. Ver sugestoes enviadas               |");
        Console.WriteLine("  +-------------------------------------------+");
        Console.WriteLine("  |   0. Sair                                 |");
        Console.WriteLine("  +===========================================+");
    }

    // ============================================================
    //   1. BUSCAR LIVRO POR NOME
    // ============================================================
    static void BuscarLivroPorNome()
    {
        Cabecalho("BUSCA POR NOME");
        Console.Write("  Digite o nome do livro (ou parte dele): ");
        string busca = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrEmpty(busca)) { Aviso("Busca vazia."); return; }

        bool encontrado = false;

        for (int i = 0; i < totalEstoque; i++)
        {
            if (estoque[i, 0].ToLower().Contains(busca))
            {
                encontrado = true;
                int qtd = int.Parse(estoque[i, 2]);
                bool disponivel = qtd > 0;

                Console.WriteLine("\n  +------------------------------------------+");
                Console.WriteLine($"  | Titulo   : {estoque[i, 0],-30} |");
                Console.WriteLine($"  | Autor    : {estoque[i, 1],-30} |");
                Console.WriteLine($"  | Genero   : {estoque[i, 3],-30} |");
                Console.WriteLine($"  | Estoque  : {qtd,-30} |");
                Console.WriteLine($"  | Status   : {(disponivel ? "DISPONIVEL" : "INDISPONIVEL"),-30} |");
                Console.WriteLine("  +------------------------------------------+");

                foreach (var emp in emprestimos)
                    if (emp[1].ToLower() == estoque[i, 0].ToLower())
                        Console.WriteLine($"  > Alugado por: {emp[0]}  (desde {emp[2]})");

                if (!disponivel)
                {
                    Console.Write("\n  Deseja entrar na fila de espera? (s/n): ");
                    if (Console.ReadLine()?.Trim().ToLower() == "s")
                        EntrarNaFila(estoque[i, 0]);
                }
            }
        }

        if (!encontrado)
        {
            Aviso($"Nenhum livro encontrado com \"{busca}\".");
            Console.Write("\n  Deseja sugerir este livro para compra? (s/n): ");
            if (Console.ReadLine()?.Trim().ToLower() == "s")
            {
                sugestoes.Add(busca);
                Sucesso("Sugestao registrada! Obrigado pelo feedback.");
            }
        }
    }

    // ============================================================
    //   2. BUSCAR POR GÊNERO  ← seleção por NÚMERO
    // ============================================================
    static void BuscarPorGenero()
    {
        Cabecalho("BUSCA POR GENERO");

        // Coleta todos os gêneros únicos presentes no estoque
        List<string> generos = new List<string>();
        for (int i = 0; i < totalEstoque; i++)
            if (!generos.Contains(estoque[i, 3]))
                generos.Add(estoque[i, 3]);

        Console.WriteLine("  Generos disponiveis:\n");
        for (int i = 0; i < generos.Count; i++)
            Console.WriteLine($"    {i + 1,2}. {generos[i]}");

        Console.Write($"\n  Digite o numero do genero (1-{generos.Count}): ");
        string entrada = Console.ReadLine()?.Trim();

        if (!int.TryParse(entrada, out int escolha) || escolha < 1 || escolha > generos.Count)
        {
            Aviso("Numero invalido.");
            return;
        }

        string generoBusca = generos[escolha - 1];

        Console.WriteLine($"\n  Livros do genero \"{generoBusca}\":\n");
        Console.WriteLine($"  {"Titulo",-40} {"Autor",-26} {"Qtd",5}  {"Status",-14}");
        Console.WriteLine($"  {new string('-', 40)} {new string('-', 26)} {new string('-', 5)}  {new string('-', 14)}");

        for (int i = 0; i < totalEstoque; i++)
        {
            if (estoque[i, 3] == generoBusca)
            {
                int qtd = int.Parse(estoque[i, 2]);
                string status = qtd > 0 ? "Disponivel" : "Indisponivel";
                Console.WriteLine($"  {Truncar(estoque[i, 0], 40),-40} {Truncar(estoque[i, 1], 26),-26} {qtd,5}  {status,-14}");
            }
        }
    }

    // ============================================================
    //   3. ALUGAR LIVRO
    // ============================================================
    static void AlugarLivro()
    {
        Cabecalho("ALUGAR LIVRO");
        Console.Write("  Nome do livro: ");
        string busca = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrEmpty(busca)) { Aviso("Entrada vazia."); return; }

        for (int i = 0; i < totalEstoque; i++)
        {
            if (estoque[i, 0].ToLower().Contains(busca))
            {
                int qtd = int.Parse(estoque[i, 2]);

                Console.WriteLine($"\n  Livro: {estoque[i, 0]}");
                Console.WriteLine($"  Estoque atual: {qtd} exemplar(es)");

                if (qtd > 0)
                {
                    Console.Write("  Seu nome: ");
                    string leitor = Console.ReadLine()?.Trim();
                    if (string.IsNullOrEmpty(leitor)) { Aviso("Nome invalido."); return; }

                    estoque[i, 2] = (qtd - 1).ToString();
                    emprestimos.Add(new string[] { leitor, estoque[i, 0], DateTime.Now.ToString("dd/MM/yyyy") });
                    Sucesso($"'{estoque[i, 0]}' alugado para {leitor} com sucesso!");
                    Console.WriteLine($"  Exemplares restantes: {estoque[i, 2]}");
                }
                else
                {
                    Aviso("Nenhum exemplar disponivel no momento.");
                    Console.Write("  Deseja entrar na fila de espera? (s/n): ");
                    if (Console.ReadLine()?.Trim().ToLower() == "s")
                        EntrarNaFila(estoque[i, 0]);
                }
                return;
            }
        }

        Aviso("Livro nao encontrado.");
    }

    // ============================================================
    //   4. DEVOLVER LIVRO
    // ============================================================
    static void DevolverLivro()
    {
        Cabecalho("DEVOLVER LIVRO");
        Console.Write("  Seu nome: ");
        string leitor = Console.ReadLine()?.Trim();

        Console.Write("  Nome do livro a devolver: ");
        string busca = Console.ReadLine()?.Trim().ToLower();

        if (string.IsNullOrEmpty(leitor) || string.IsNullOrEmpty(busca))
        { Aviso("Dados invalidos."); return; }

        bool removido = false;
        for (int i = 0; i < emprestimos.Count; i++)
        {
            if (emprestimos[i][0].ToLower() == leitor.ToLower() &&
                emprestimos[i][1].ToLower().Contains(busca))
            {
                emprestimos.RemoveAt(i);
                removido = true;
                break;
            }
        }

        for (int i = 0; i < totalEstoque; i++)
        {
            if (estoque[i, 0].ToLower().Contains(busca))
            {
                int qtd = int.Parse(estoque[i, 2]);
                estoque[i, 2] = (qtd + 1).ToString();

                string registro = $"{estoque[i, 0]} - por {leitor} em {DateTime.Now:dd/MM/yyyy}";
                historicoDevoluções.Push(registro);

                Sucesso("Devolucao registrada com sucesso!");
                Console.WriteLine($"  Livro       : {estoque[i, 0]}");
                Console.WriteLine($"  Leitor      : {leitor}");
                Console.WriteLine($"  Estoque agora: {estoque[i, 2]} exemplar(es)");

                if (filaEspera.Count > 0)
                    Console.WriteLine("\n  Aviso: Ha leitores na fila de espera para este livro. Verifique a fila (opcao 6).");

                return;
            }
        }

        Aviso("Livro nao encontrado no sistema.");
    }

    // ============================================================
    //   5. EMPRÉSTIMOS ATIVOS
    // ============================================================
    static void MostrarEmprestimosAtivos()
    {
        Cabecalho("EMPRESTIMOS ATIVOS");

        if (emprestimos.Count == 0)
        {
            Console.WriteLine("  Nenhum emprestimo ativo no momento.");
            return;
        }

        Console.WriteLine($"  {"Leitor",-20} {"Titulo",-40} {"Data",-12}");
        Console.WriteLine($"  {new string('-', 20)} {new string('-', 40)} {new string('-', 12)}");

        foreach (var emp in emprestimos)
            Console.WriteLine($"  {Truncar(emp[0], 20),-20} {Truncar(emp[1], 40),-40} {emp[2],-12}");

        Console.WriteLine($"\n  Total: {emprestimos.Count} emprestimo(s) ativo(s).");
    }

    // ============================================================
    //   6. FILA DE ESPERA
    // ============================================================
    static void MostrarFilaEspera()
    {
        Cabecalho("FILA DE ESPERA");

        if (filaEspera.Count == 0)
        {
            Console.WriteLine("  Fila vazia no momento.");
            return;
        }

        int pos = 1;
        foreach (string item in filaEspera)
            Console.WriteLine($"  {pos++,2}. {item}");

        Console.WriteLine($"\n  Total na fila: {filaEspera.Count} pessoa(s).");
    }

    // ============================================================
    //   7. HISTÓRICO DE DEVOLUÇÕES
    // ============================================================
    static void MostrarHistoricoDevoluções()
    {
        Cabecalho("HISTORICO DE DEVOLUCOES");

        if (historicoDevoluções.Count == 0)
        {
            Console.WriteLine("  Nenhuma devolucao registrada ainda.");
            return;
        }

        int num = 1;
        foreach (string d in historicoDevoluções)
            Console.WriteLine($"  {num++,2}. {d}");
    }

    // ============================================================
    //   8. ESTOQUE COMPLETO  ← mostra todos os livros/gêneros
    // ============================================================
    static void MostrarEstoque()
    {
        Cabecalho("ESTOQUE COMPLETO");

        Console.WriteLine($"  {"#",-4} {"Titulo",-40} {"Autor",-26} {"Qtd",5}  {"Genero",-22} {"Status",-14}");
        Console.WriteLine($"  {new string('-', 4)} {new string('-', 40)} {new string('-', 26)} {new string('-', 5)}  {new string('-', 22)} {new string('-', 14)}");

        for (int i = 0; i < totalEstoque; i++)
        {
            int qtd = int.Parse(estoque[i, 2]);
            string status = qtd > 0 ? "Disponivel" : "Indisponivel";
            Console.WriteLine($"  {i + 1,-4} {Truncar(estoque[i, 0], 40),-40} {Truncar(estoque[i, 1], 26),-26} {qtd,5}  {Truncar(estoque[i, 3], 22),-22} {status,-14}");
        }

        Console.WriteLine($"\n  Total: {totalEstoque} titulo(s) cadastrado(s).");
    }

    // ============================================================
    //   9. ORDENAR E EXIBIR
    // ============================================================
    static void OrdenarEExibir()
    {
        Cabecalho("ORDENACAO");
        Console.WriteLine("  1. Alfabetica por titulo");
        Console.WriteLine("  2. Por quantidade (menor para maior)");
        Console.WriteLine("  3. Por genero (A-Z)");
        Console.Write("\n  Escolha: ");
        string op = Console.ReadLine()?.Trim();

        switch (op)
        {
            case "1":
                OrdenarAlfabetico();
                Console.WriteLine("\n  Livros em ordem alfabetica:\n");
                MostrarLivros();
                break;

            case "2":
                OrdenarPorQuantidade();
                Console.WriteLine("\n  Estoque ordenado por quantidade:\n");
                MostrarEstoque();
                break;

            case "3":
                OrdenarPorGenero();
                Console.WriteLine("\n  Estoque ordenado por genero:\n");
                MostrarEstoque();
                break;

            default:
                Aviso("Opcao invalida.");
                break;
        }
    }

    // ============================================================
    //   10. SUGERIR LIVRO
    // ============================================================
    static void SugerirLivro()
    {
        Cabecalho("SUGERIR LIVRO");
        Console.WriteLine("  Nao encontrou o livro que procurava?");
        Console.WriteLine("  Envie uma sugestao para a biblioteca adquirir!\n");
        Console.Write("  Nome do livro sugerido: ");
        string sugestao = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(sugestao)) { Aviso("Sugestao vazia."); return; }

        Console.Write("  Autor (opcional - pressione Enter para pular): ");
        string autor = Console.ReadLine()?.Trim();

        string entrada = string.IsNullOrEmpty(autor) ? sugestao : $"{sugestao} (Autor: {autor})";
        sugestoes.Add(entrada);
        Sucesso("Sugestao registrada com sucesso! Obrigado pelo feedback.");
    }

    // ============================================================
    //   11. VER SUGESTÕES
    // ============================================================
    static void MostrarSugestoes()
    {
        Cabecalho("SUGESTOES DOS LEITORES");

        if (sugestoes.Count == 0)
        {
            Console.WriteLine("  Nenhuma sugestao registrada ainda.");
            return;
        }

        for (int i = 0; i < sugestoes.Count; i++)
            Console.WriteLine($"  {i + 1,3}. {sugestoes[i]}");

        Console.WriteLine($"\n  Total: {sugestoes.Count} sugestao(oes).");
    }

    // ============================================================
    //   AUXILIAR: Entrar na fila de espera
    // ============================================================
    static void EntrarNaFila(string tituloLivro)
    {
        Console.Write("  Seu nome para entrar na fila: ");
        string nome = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(nome)) { Aviso("Nome invalido."); return; }

        filaEspera.Enqueue($"{nome} -> {tituloLivro}");
        Sucesso($"{nome} adicionado(a) a fila de espera para '{tituloLivro}'.");
    }

    // ============================================================
    //   MÉTODO: Adicionar ao VETOR
    // ============================================================
    static void AdicionarLivro(string titulo)
    {
        if (totalLivros < nomesLivros.Length)
        {
            nomesLivros[totalLivros] = titulo;
            totalLivros++;
        }
    }

    static void MostrarLivros()
    {
        for (int i = 0; i < totalLivros; i++)
            Console.WriteLine($"  [{i + 1,3}] {nomesLivros[i]}");
    }

    // ============================================================
    //   MÉTODO: Adicionar à MATRIZ
    // ============================================================
    static void AdicionarEstoque(string titulo, string autor, string quantidade, string genero)
    {
        if (totalEstoque < estoque.GetLength(0))
        {
            estoque[totalEstoque, 0] = titulo;
            estoque[totalEstoque, 1] = autor;
            estoque[totalEstoque, 2] = quantidade;
            estoque[totalEstoque, 3] = genero;
            totalEstoque++;
        }
    }

    // ============================================================
    //   ORDENAÇÕES
    // ============================================================
    static void OrdenarAlfabetico()
    {
        for (int i = 0; i < totalLivros - 1; i++)
            for (int j = 0; j < totalLivros - 1 - i; j++)
                if (string.Compare(nomesLivros[j], nomesLivros[j + 1]) > 0)
                {
                    string temp = nomesLivros[j];
                    nomesLivros[j] = nomesLivros[j + 1];
                    nomesLivros[j + 1] = temp;
                }
    }

    static void OrdenarPorQuantidade()
    {
        for (int i = 0; i < totalEstoque - 1; i++)
            for (int j = 0; j < totalEstoque - 1 - i; j++)
            {
                int qtdA = int.Parse(estoque[j, 2]);
                int qtdB = int.Parse(estoque[j + 1, 2]);
                if (qtdA > qtdB) TrocarLinhas(j, j + 1);
            }
    }

    static void OrdenarPorGenero()
    {
        for (int i = 0; i < totalEstoque - 1; i++)
            for (int j = 0; j < totalEstoque - 1 - i; j++)
                if (string.Compare(estoque[j, 3], estoque[j + 1, 3]) > 0)
                    TrocarLinhas(j, j + 1);
    }

    static void TrocarLinhas(int a, int b)
    {
        for (int col = 0; col < 4; col++)
        {
            string temp = estoque[a, col];
            estoque[a, col] = estoque[b, col];
            estoque[b, col] = temp;
        }
    }

    // ============================================================
    //   HELPERS VISUAIS
    // ============================================================

    // Garante que a string caiba na coluna; trunca com "..." se necessário
    static string Truncar(string s, int max)
    {
        if (s == null) return "".PadRight(max);
        if (s.Length <= max) return s;
        return s.Substring(0, max - 3) + "...";
    }

    static void Cabecalho(string titulo)
    {
        int largura = 46;
        string linha = new string('=', largura);
        Console.WriteLine($"  {linha}");
        Console.WriteLine($"  {titulo.PadLeft((largura + titulo.Length) / 2).PadRight(largura)}");
        Console.WriteLine($"  {linha}\n");
    }

    static void Sucesso(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n  [OK] {msg}");
        Console.ResetColor();
    }

    static void Aviso(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  [!] {msg}");
        Console.ResetColor();
    }
}
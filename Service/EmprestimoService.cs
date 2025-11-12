
using Domain;
using Repository;

namespace Service;

public class EmprestimoService : IEmprestimoService
{
    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly ILivroRepository _livroRepository;
    private readonly IMultaRepository _multaRepository;
    private readonly double valorMultaPorDiaAtraso = 1.0;

    public EmprestimoService(IEmprestimoRepository emprestimoRepository, ILivroRepository livroRepository, IMultaRepository multaRepository)
    {
        _emprestimoRepository = emprestimoRepository;
        _livroRepository = livroRepository;
        _multaRepository = multaRepository;
    }
    public void RealizarEmprestimo(string isbn, int idUsuario, DateTime dataPrevistaDevolucao)
    {
        var emprestimosAtivos = _emprestimoRepository.GetEmprestimosAtivosUsuario(idUsuario);
        if(emprestimosAtivos.Count() >= 3)
        {
            throw new InvalidOperationException("Usuário já possui 3 empréstimos ativos.");
        }

        var livro = _livroRepository.GetLivro(isbn);

        if(livro.status != StatusLivro.DISPONIVEL)
        {
            throw new InvalidOperationException("Livro não está disponível para empréstimo.");
        }

        var emprestimosUsuario = _emprestimoRepository.GetAllEmprestimosUsuario(idUsuario);

        foreach (var item in emprestimosUsuario)
        {
            var multasPendentes = _multaRepository.GetMultasPendentesEmprestimo(item.id);
            if(multasPendentes.Any())
            {
                throw new InvalidOperationException("Usuário possui multas pendentes.");
            }
        }

        var emprestimo = new Emprestimo
        {
            isbnLivro = isbn,
            idUsuario = idUsuario,
            dataEmprestimo = DateTime.Now,
            dataPrevistaDevolucao = dataPrevistaDevolucao
        };

        _emprestimoRepository.AddEmprestimo(emprestimo);
        _emprestimoRepository.UpdateEmprestimoStatus(emprestimo.id, StatusEmprestimo.ATIVO);
        _livroRepository.UpdateLivro(isbn, StatusLivro.EMPRESTADO);
    }

    public void RegistrarDevolucao(string isbn, int idUsuario)
    {
        var emprestimosAtivos = _emprestimoRepository.GetEmprestimosAtivosUsuario(idUsuario);
        var emprestimoAtual = emprestimosAtivos.FirstOrDefault(e => e.isbnLivro == isbn);
        if(emprestimoAtual == null)
        {
            throw new InvalidOperationException("Nenhum empréstimo ativo encontrado para este livro e usuário.");
        }

        if(emprestimoAtual.dataPrevistaDevolucao < DateTime.Now)
        {
            var multaDiasAtraso = (DateTime.Now - emprestimoAtual.dataPrevistaDevolucao).Days;
            var valorMulta = multaDiasAtraso * valorMultaPorDiaAtraso;

            var multa = new Multa
            {
                idEmprestimo = emprestimoAtual.id,
                valorMulta = valorMulta,
                status = StatusMulta.PENDENTE
            };
            _multaRepository.AddMulta(multa);

        }

        _emprestimoRepository.UpdateEmprestimoStatus(emprestimoAtual.id, StatusEmprestimo.FINALIZADO, DateTime.Now);
        _livroRepository.UpdateLivro(isbn, StatusLivro.DISPONIVEL);
    }
}

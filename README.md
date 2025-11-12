# Gerenciamento de Livros — Regras de Negócio

Este documento descreve as regras de negócio definidas pelo modelo de domínio presente no projeto.

## Visão geral do modelo
- `Usuario` (arquivo: `Domain\Usuario.cs`)
  - Campos: `id`, `nome`, `email`, `tipo`, `dataCadastro`
  - Enum `Tipos`: `ALUNO`, `PROFESSOR`, `FUNCIONARIO`

- `Livro` (arquivo: `Domain\Livro.cs`)
  - Campos: `isbn`, `titulo`, `autor`, `categoria`, `status`, `dataCadastro`
  - Enum `Categorias`: `FICCAO`, `TECNICO`, `DIDATICO`
  - Enum `StatusLivro`: `DISPONIVEL`, `EMPRESTADO`, `RESERVADO`

- `Emprestimo` (arquivo: `Domain\Emprestimo.cs`)
  - Campos: `id`, `isbnLivro`, `idUsuario`, `dataEmprestimo`, `dataPrevistaDevolucao`, `status`, `dataRealDevolucao`
  - Enum `StatusEmprestimo`: `ATIVO`, `FINALIZADO`, `ATRASADO`

- `Multa` (arquivo: `Domain\Multa.cs`)
  - Campos: `idEmprestimo`, `valorMulta`, `status`
  - Enum `StatusMulta`: `PENDENTE`, `PAGA`

## Regras de negócio principais

1. Validação e identidade
   - `Usuario.id` e `Livro.isbn` são identificadores do domínio e devem ser únicos.
   - `Usuario.nome` e `Usuario.email` são obrigatórios; `email` deve ter formato válido.
   - `Livro.titulo` e `Livro.autor` são obrigatórios.
   - `dataCadastro` (em `Usuario` e `Livro`) deve ser registrada ao criar a entidade.

2. Empréstimo de livros
   - Um `Emprestimo` só pode ser criado se:
     - O `Usuario` (referenciado por `Emprestimo.idUsuario`) existir.
     - O `Livro` (referenciado por `Emprestimo.isbnLivro`) existir e seu `status` for `DISPONIVEL`.
   - Ao criar `Emprestimo`:
     - `dataEmprestimo` deve ser definida (normalmente `DateTime.Now`).
     - `dataPrevistaDevolucao` deve ser informada pela regra de negócio (política externa ao modelo).
     - `status` inicial deve ser `ATIVO`.
     - O `Livro.status` deve ser atualizado para `EMPRESTADO` (ou conforme reservas).
   - Ao registrar devolução:
     - Preencher `dataRealDevolucao`.
     - Atualizar `status` para `FINALIZADO`.
     - Atualizar `Livro.status` para `DISPONIVEL` (ou para `RESERVADO` se houver reserva pendente).
   - A transição para `ATRASADO`:
     - Se a data atual for posterior a `dataPrevistaDevolucao` e `dataRealDevolucao` for `null`, o `Emprestimo.status` deve passar para `ATRASADO`.

3. Multas
   - Uma `Multa` está associada a um `Emprestimo` via `idEmprestimo`.
   - Multa é gerada quando um `Emprestimo` se torna `ATRASADO`.
   - `valorMulta` deve ser calculado por uma política de negócio (não implementada nos modelos).
   - `status` inicia em `PENDENTE` e muda para `PAGA` quando quitada.

4. Reservas
   - O modelo define o `StatusLivro.RESERVADO`.
   - Implementação de filas de reserva não está presente, mas semanticamente:
     - Um livro `RESERVADO` não está disponível para empréstimo por outros usuários até que a reserva seja atendida/expirada.
     - Alocar/reservar um livro deve alterar `status` para `RESERVADO`.

5. Persistência e repositórios
   - `Repository\IUsuarioRepository.cs` expõe:
     - `IEnumerable<Usuario> GetAllUsuarios()`
     - `Usuario GetUsuario(int id)`
     - `void AddUsuario(Usuario usuario)`
   - Repositórios devem garantir integridade referencial (ex.: não permitir empréstimo para usuário inexistente).

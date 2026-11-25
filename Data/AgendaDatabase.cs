using AgendaTarefas.Models;
using SQLite;

namespace AgendaTarefas.Data;

/// <summary>
/// Camada de acesso a dados (DAO) da aplicação.
/// Centraliza a conexão SQLite e todas as operações CRUD das três tabelas:
/// Prioridades, Categorias e Tarefas.
/// </summary>
public class AgendaDatabase
{
	private readonly string _caminhoBanco;
	private readonly SemaphoreSlim _semaforo = new(1, 1);
	private SQLiteAsyncConnection? _conexao;

	public AgendaDatabase()
	{
		_caminhoBanco = Path.Combine(FileSystem.AppDataDirectory, "agenda.db3");
	}

	private async Task<SQLiteAsyncConnection> ObterConexaoAsync()
	{
		if (_conexao is not null)
			return _conexao;

		await _semaforo.WaitAsync();
		try
		{
			if (_conexao is null)
			{
				var conexao = new SQLiteAsyncConnection(_caminhoBanco);
				await conexao.CreateTablesAsync<Prioridade, Categoria, Tarefa>();
				await SemearDadosAsync(conexao);
				_conexao = conexao;
			}
		}
		finally
		{
			_semaforo.Release();
		}

		return _conexao!;
	}

	private static async Task SemearDadosAsync(SQLiteAsyncConnection db)
	{
		if (await db.Table<Prioridade>().CountAsync() == 0)
		{
			await db.InsertAllAsync(new[]
			{
				new Prioridade { Nome = "Alta", Nivel = 3, Cor = "#E53935" },
				new Prioridade { Nome = "Média", Nivel = 2, Cor = "#FB8C00" },
				new Prioridade { Nome = "Baixa", Nivel = 1, Cor = "#43A047" },
			});
		}

		if (await db.Table<Categoria>().CountAsync() == 0)
		{
			await db.InsertAllAsync(new[]
			{
				new Categoria { Nome = "Pessoal", Cor = "#8E24AA" },
				new Categoria { Nome = "Trabalho", Cor = "#1E88E5" },
				new Categoria { Nome = "Estudos", Cor = "#00897B" },
			});
		}

		if (await db.Table<Tarefa>().CountAsync() == 0)
		{
			await db.InsertAllAsync(new[]
			{
				new Tarefa
				{
					Titulo = "Estudar .NET MAUI",
					Descricao = "Rever data binding, Shell e MVVM.",
					DataLimite = DateTime.Today.AddDays(1),
					CategoriaId = 3,
					PrioridadeId = 1,
				},
				new Tarefa
				{
					Titulo = "Enviar relatório mensal",
					Descricao = "Consolidar números e enviar por e-mail.",
					DataLimite = DateTime.Today.AddDays(3),
					CategoriaId = 2,
					PrioridadeId = 2,
				},
				new Tarefa
				{
					Titulo = "Pagar conta de luz",
					Descricao = "Vencimento já passou.",
					DataLimite = DateTime.Today.AddDays(-2),
					CategoriaId = 1,
					PrioridadeId = 1,
				},
				new Tarefa
				{
					Titulo = "Comprar mantimentos",
					Descricao = "Arroz, feijão, café e frutas.",
					DataLimite = DateTime.Today.AddDays(-1),
					Concluida = true,
					CategoriaId = 1,
					PrioridadeId = 3,
				},
			});
		}
	}

	// ---------- Tarefas ----------

	public async Task<List<Tarefa>> ObterTarefasAsync()
	{
		var db = await ObterConexaoAsync();

		var tarefas = await db.Table<Tarefa>().OrderBy(t => t.DataLimite).ToListAsync();
		var categorias = (await db.Table<Categoria>().ToListAsync()).ToDictionary(c => c.Id);
		var prioridades = (await db.Table<Prioridade>().ToListAsync()).ToDictionary(p => p.Id);

		foreach (var tarefa in tarefas)
		{
			categorias.TryGetValue(tarefa.CategoriaId, out var categoria);
			prioridades.TryGetValue(tarefa.PrioridadeId, out var prioridade);
			tarefa.Categoria = categoria;
			tarefa.Prioridade = prioridade;
		}

		return tarefas;
	}

	public async Task<Tarefa?> ObterTarefaAsync(int id)
	{
		var db = await ObterConexaoAsync();
		var tarefa = await db.Table<Tarefa>().Where(t => t.Id == id).FirstOrDefaultAsync();
		if (tarefa is not null)
		{
			tarefa.Categoria = await db.Table<Categoria>().Where(c => c.Id == tarefa.CategoriaId).FirstOrDefaultAsync();
			tarefa.Prioridade = await db.Table<Prioridade>().Where(p => p.Id == tarefa.PrioridadeId).FirstOrDefaultAsync();
		}
		return tarefa;
	}

	public async Task<int> SalvarTarefaAsync(Tarefa tarefa)
	{
		var db = await ObterConexaoAsync();
		return tarefa.Id == 0
			? await db.InsertAsync(tarefa)
			: await db.UpdateAsync(tarefa);
	}

	public async Task<int> ExcluirTarefaAsync(Tarefa tarefa)
	{
		var db = await ObterConexaoAsync();
		return await db.DeleteAsync(tarefa);
	}

	// ---------- Categorias ----------

	public async Task<List<Categoria>> ObterCategoriasAsync()
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Categoria>().OrderBy(c => c.Nome).ToListAsync();
	}

	public async Task<Categoria?> ObterCategoriaAsync(int id)
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Categoria>().Where(c => c.Id == id).FirstOrDefaultAsync();
	}

	public async Task<int> SalvarCategoriaAsync(Categoria categoria)
	{
		var db = await ObterConexaoAsync();
		return categoria.Id == 0
			? await db.InsertAsync(categoria)
			: await db.UpdateAsync(categoria);
	}

	public async Task<int> ExcluirCategoriaAsync(Categoria categoria)
	{
		var db = await ObterConexaoAsync();
		return await db.DeleteAsync(categoria);
	}

	public async Task<int> ContarTarefasDaCategoriaAsync(int categoriaId)
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Tarefa>().Where(t => t.CategoriaId == categoriaId).CountAsync();
	}

	// ---------- Prioridades ----------

	public async Task<List<Prioridade>> ObterPrioridadesAsync()
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Prioridade>().OrderByDescending(p => p.Nivel).ToListAsync();
	}

	public async Task<Prioridade?> ObterPrioridadeAsync(int id)
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Prioridade>().Where(p => p.Id == id).FirstOrDefaultAsync();
	}

	public async Task<int> SalvarPrioridadeAsync(Prioridade prioridade)
	{
		var db = await ObterConexaoAsync();
		return prioridade.Id == 0
			? await db.InsertAsync(prioridade)
			: await db.UpdateAsync(prioridade);
	}

	public async Task<int> ExcluirPrioridadeAsync(Prioridade prioridade)
	{
		var db = await ObterConexaoAsync();
		return await db.DeleteAsync(prioridade);
	}

	public async Task<int> ContarTarefasDaPrioridadeAsync(int prioridadeId)
	{
		var db = await ObterConexaoAsync();
		return await db.Table<Tarefa>().Where(t => t.PrioridadeId == prioridadeId).CountAsync();
	}

	// ---------- Dados de exemplo ----------

	public async Task<int> AdicionarExemplosAsync()
	{
		var db = await ObterConexaoAsync();
		var exemplos = new[]
		{
			new Tarefa
			{
				Titulo = "Revisar prova de Mobile",
				Descricao = "Lista de exercícios sobre componentes.",
				DataLimite = DateTime.Today.AddDays(2),
				CategoriaId = 3,
				PrioridadeId = 1,
			},
			new Tarefa
			{
				Titulo = "Agendar dentista",
				Descricao = "Retorno semestral.",
				DataLimite = DateTime.Today.AddDays(7),
				CategoriaId = 1,
				PrioridadeId = 3,
			},
			new Tarefa
			{
				Titulo = "Preparar apresentação",
				Descricao = "Slides do trabalho final.",
				DataLimite = DateTime.Today.AddDays(4),
				CategoriaId = 2,
				PrioridadeId = 2,
			},
		};

		var inseridas = 0;
		foreach (var exemplo in exemplos)
		{
			var existe = await db.Table<Tarefa>().Where(t => t.Titulo == exemplo.Titulo).CountAsync();
			if (existe == 0)
				inseridas += await db.InsertAsync(exemplo);
		}
		return inseridas;
	}
}

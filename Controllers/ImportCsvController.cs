using CsvHelper;
using CsvHelper.Configuration;
using EquipamentosApi.Services.Interfaces;
using EquipamentosApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace EquipamentosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ImportacaoController : ControllerBase
    {
        private readonly IEquipamentoService _service;

        public ImportacaoController(IEquipamentoService service)
        {
            _service = service;
        }

        [HttpPost("csv")]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Arquivo não enviado");

            if (!Path.GetExtension(file.FileName)
                .Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Arquivo precisa ser CSV");
            }

            var equipamentos = new List<CreateEquipamentoDto>();

            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream))
            using (var csv = new CsvReader(
                reader,
                new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    Delimiter = ",",
                    HeaderValidated = null,
                    MissingFieldFound = null
                }))
            {
                var registros = csv.GetRecords<dynamic>();

                foreach (var item in registros)
                {
                    var linha = (IDictionary<string, object>)item;

                    equipamentos.Add(new CreateEquipamentoDto
                    {
                        Tag = linha["Tag"]?.ToString() ?? "",
                        Tipo = linha["Tipo"]?.ToString() ?? "",
                        Setor = linha["Setor"]?.ToString() ?? "",
                        Usuario = linha["Usuario"]?.ToString() ?? "",
                        Modelo = linha["Modelo"]?.ToString() ?? "",
                        Geracao = linha["Geracao"]?.ToString() ?? "",

                        ValorAluguel =
                            decimal.TryParse(
                                linha["ValorAluguel"]?.ToString(),
                                out decimal valor
                            )
                            ? valor
                            : 0,

                        Ativo =
                            linha["Ativo"]?.ToString()?.ToLower() == "true",

                        DataChegada = DateTime
                    });
                }
            }

            var erros = new List<object>();
            int importados = 0;

            foreach (var item in equipamentos)
            {
                try
                {
                    await _service.CreateAsync(item);
                    importados++;
                }
                catch (Exception erroEx)
                {
                    Console.WriteLine(erroEx.Message);

                    erros.Add(new
                    {
                        tag = item.Tag,
                        erro = erroEx.Message
                    });
                }
            }

            return Ok(new
            {
                importados,
                erros
            });
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Validacoes.Models;

namespace Validacoes.Controllers;

public class VeiculoController : Controller
{
    // Lista estática para armazenar veículos em memória (em produção seria um banco de dados)
    private static List<Veiculo> _veiculos = new List<Veiculo>();
    private static int _proximoId = 1;

    [HttpGet]
    public IActionResult Cadastrar()
    {
        var viewModel = new VeiculoViewModel();
        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Cadastrar(VeiculoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        var veiculo = new Veiculo()
        {
            Id = _proximoId++,
            Placa = model.Placa?.ToUpper(),
            Renavam = model.Renavam,
            Chassi = model.Chassi?.ToUpper(),
            AnoFabricacao = model.AnoFabricacao,
            AnoModelo = model.AnoModelo,
            TipoCombustivel = model.TipoCombustivel,
            ValorSeguro = model.ValorSeguro,
            NomeProprietario = model.NomeProprietario
        };
        
        // Adicionar o veículo à lista
        _veiculos.Add(veiculo);
        
        TempData["Sucesso"] = "Veículo cadastrado com sucesso!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_veiculos);
    }

    [HttpPost]
    public IActionResult Excluir(int id)
    {
        var veiculo = _veiculos.FirstOrDefault(v => v.Id == id);
        if (veiculo != null)
        {
            _veiculos.Remove(veiculo);
            TempData["Sucesso"] = "Veículo excluído com sucesso!";
        }
        else
        {
            TempData["Erro"] = "Veículo não encontrado.";
        }
        
        return RedirectToAction("Index");
    }
}

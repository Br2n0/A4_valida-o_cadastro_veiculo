using Microsoft.AspNetCore.Mvc;
using Validacoes.Models;

namespace Validacoes.Controllers;

public class UsuarioController : Controller
{
    [HttpGet]
    public IActionResult Cadastrar()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Cadastrar(UsuarioViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        
        var usuario = new Usuario()
        {
            Id = model.Id,
            Nome = model.Nome,
            Email = model.Email,
            Senha = model.Senha,
            Idade = model.Idade,
            Telefone = model.Telefone,
            CPF = model.CPF,
        };
        
        
        //para ter um loop
        //
        
        return RedirectToAction("Index");
    }
}
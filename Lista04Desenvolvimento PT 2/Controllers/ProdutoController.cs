namespace Lista04Desenvolvimento_PT_2.Controllers
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;


    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        
        private static readonly List<Produto> _produtos = new List<Produto>();

       
        [HttpGet]
        public ActionResult<IEnumerable<Produto>> GetAll()
        {
            return Ok(_produtos);
        }

       
        [HttpGet("{codigo}")]
        public ActionResult<Produto> GetByCodigo(string codigo)
        {
            var produto = _produtos.FirstOrDefault(p => p.CodigoProduto == codigo);
            if (produto == null) return NotFound(new { message = "Produto não encontrado." });
            return Ok(produto);
        }

       
        [HttpPost]
        public ActionResult<Produto> Create([FromBody] Produto produto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_produtos.Any(p => p.CodigoProduto == produto.CodigoProduto))
                return Conflict(new { message = "Já existe produto com esse código." });

            _produtos.Add(produto);
            return CreatedAtAction(nameof(GetByCodigo), new { codigo = produto.CodigoProduto }, produto);
        }

   
        [HttpPut("{codigo}")]
        public ActionResult Update(string codigo, [FromBody] Produto produto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = _produtos.FirstOrDefault(p => p.CodigoProduto == codigo);
            if (existing == null) return NotFound(new { message = "Produto não encontrado." });

            if (!string.Equals(produto.CodigoProduto, codigo) &&
                _produtos.Any(p => p.CodigoProduto == produto.CodigoProduto))
                return Conflict(new { message = "Outro produto já possui esse código." });

            existing.Descricao = produto.Descricao;
            existing.Preco = produto.Preco;
            existing.Estoque = produto.Estoque;
            

            return NoContent();
        }

        
        [HttpDelete("{codigo}")]
        public ActionResult Delete(string codigo)
        {
            var existing = _produtos.FirstOrDefault(p => p.CodigoProduto == codigo);
            if (existing == null) return NotFound(new { message = "Produto não encontrado." });

            _produtos.Remove(existing);
            return NoContent();
        }
    }
}


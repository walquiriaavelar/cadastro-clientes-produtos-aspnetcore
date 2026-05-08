using System;

namespace Cadastro.Domain.Entities
{
    public class BaseModel
    {
        public virtual int Id { get; set; }

        public DateTime DataCadastro { get; set; } = DateTime.Now;
    }
}
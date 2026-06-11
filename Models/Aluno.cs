    using System.ComponentModel.DataAnnotations;

    namespace ExFormulariosModels.Models


    {
        public class Aluno
        {
            [Required(ErrorMessage = "Nome é obrigatório")]
            [StringLength(30)]
            public string nome { get; set; }

            [Required(ErrorMessage = "Curso é obrigatório")]
            [StringLength(30)]
            public string curso { get; set; }

            [Required(ErrorMessage = "O email é obrigatório")]
            [EmailAddress(ErrorMessage = "Email inválido")]
            public string email { get; set; }

            [Required(ErrorMessage = "O RA é obrigatório")]
        [StringLength(9)]
            public string RA { get; set; }

            [Required(ErrorMessage = "Data de nascimento é obrigatória")]
        public string dataNascimento { get; set; }
        }
    }

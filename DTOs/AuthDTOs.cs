using System.ComponentModel.DataAnnotations;

namespace EquipamentosApi.DTOs {
    public class LoginDto {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Senha { get; set; } = string.Empty;
    }

    public class LoginResponseDto {
        public string Token { get; set; } = string.Empty;
        public DateTime Expiracao { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
}
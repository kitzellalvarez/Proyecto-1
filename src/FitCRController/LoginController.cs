using FitCRModels;

namespace FitCRController
{
    /// <summary>
    /// Revisa el ingreso de una persona al sistema.
    /// </summary>
    public class LoginController
    {
        /// <summary>
        /// Crea el controlador con el servicio que contiene los usuarios.
        /// </summary>
        public LoginController(InformationService informationService)
        {
            this.InformationService = informationService;
            this.Mensaje = string.Empty;
        }

        /// <summary>
        /// Servicio donde está la lista de usuarios y la persona que inicia sesión.
        /// </summary>
        public InformationService InformationService { get; set; }

        /// <summary>
        /// Explica por qué el ingreso no se permitió. Queda vacío si la contraseña no coincide.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Comprueba el nombre de usuario, o el correo, y la contraseña.
        /// Si son correctos y la cuenta está activa, guarda a esa persona como usuario actual.
        /// </summary>
        public bool Ingresar(string nombreUsuario, string contrasena)
        {
            this.Mensaje = string.Empty;
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(contrasena))
            {
                return false;
            }

            foreach (var usuario in this.InformationService.Usuarios)
            {
                if (this.Coincide(usuario, nombreUsuario, contrasena))
                {
                    return this.Entrar(usuario);
                }
            }

            foreach (var entrenador in this.InformationService.Entrenadores)
            {
                if (this.Coincide(entrenador, nombreUsuario, contrasena))
                {
                    return this.Entrar(entrenador);
                }
            }

            return false;
        }

        private bool Entrar(Usuario persona)
        {
            if (persona.Activo == 0)
            {
                this.Mensaje = "Esta cuenta está desactivada.";
                return false;
            }

            this.InformationService.UsuarioActual = persona;
            return true;
        }

        private bool Coincide(Usuario persona, string nombreUsuario, string contrasena)
        {
            var usuarioCoincide = persona.NombreUsuario == nombreUsuario || persona.Correo == nombreUsuario;
            return usuarioCoincide && persona.Contrasena == contrasena;
        }
    }
}

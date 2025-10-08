namespace profilesAspire.ApiService.Models;

  //Declaro el modelo de la base de datos a la que se accederá a traves de mi formulario de iniciar sesión o registro
    public class TodoItem
    {
        public long Id { get; set; }
        public string? Name { get; set; }        //Declaro el nombre del usuario
        public string? Username { get; set; }    //Declaro el apellido del usuario
        public string? Email { get; set; }       //Declaro el email del usuario
        public string? TelephoneNumber { get; set; } //Declaro el número de teléfono del usuario
        public string? Password { get; set; }    //Declaro la contraseña del usuario
    }
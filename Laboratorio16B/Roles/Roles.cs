using Laboratorio16B.Roles;

namespace Laboratorio16B

{
    public static class ValidationHelper
    {

        public static UserValidationResult GetRole(string username, string password)
        {
            UserValidationResult validationResult = new UserValidationResult();

            // Aquí puedes realizar la lógica para validar el nombre de usuario y la contraseña
            // y asignar el rol correspondiente según la lógica de tu aplicación.

            // Ejemplo de validación básica:
            if (username == "Juan" && password == "admin123")
            {
                validationResult.IsValid = true;
                validationResult.Role = "Administrator";
            }
            else if (username == "Daniel" && password == "user123")
            {
                validationResult.IsValid = true;
                validationResult.Role = "User";
            }
            else
            {
                validationResult.IsValid = false;
                validationResult.Role = "Guest";
            }

            return validationResult;
        }

    }
}
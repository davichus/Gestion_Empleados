namespace Gestion_Empleados.Api.Responses
{
    public class ApiResponse<T>
    {
        public bool exitoso { get; set; }
        public string mensaje { get; set; }
        public int codigo { get; set; }
        public IReadOnlyList<T> datos { get; set; }= new List<T>();
        public List<string> errores { get; set; } = new List<string>();

        public static ApiResponse<T> Success(
            string mensaje, 
            int codigo, 
            IReadOnlyList<T>? datos = null)
        {
            return new ApiResponse<T>
            {
                exitoso = true,
                mensaje = mensaje,
                codigo = codigo,
                datos = datos ?? new List<T>(),
                errores = new List<string>()
            };
        }

        public static ApiResponse<T> Failure(
    string mensaje,
    int codigo,
    List<string>? errores = null)
        {
            return new ApiResponse<T>
            {
                exitoso = false,
                mensaje = mensaje,
                codigo = codigo,
                datos = new List<T>(),
                errores = errores ?? new List<string>()
            };
        }
    }
}

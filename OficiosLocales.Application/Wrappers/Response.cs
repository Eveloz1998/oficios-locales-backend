using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OficiosLocales.Application.Wrappers
{
    public class Response<T>
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; }
        public T Data { get; set; }

        public Response()
        {
        }

        // Constructor para respuestas exitosas
        public Response(T data, string message = null)
        {
            Succeeded = true;
            Message = message ?? "Petición exitosa";
            Data = data;
            Errors = null;
        }

        // Constructor para respuestas fallidas
        public Response(string message)
        {
            Succeeded = false;
            Message = message;
            Errors = new List<string> { message };
        }
    }
}

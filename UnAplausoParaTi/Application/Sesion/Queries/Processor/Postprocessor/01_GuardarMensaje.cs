using static System.Runtime.InteropServices.JavaScript.JSType;
using UnAplausoParaTi.Models;
using UnAplausoParaTi.Application.Common;

namespace UnAplausoParaTi.Application.Sesion.Queries.Processor.Postprocessor
{
    public class _01_GuardarMensaje 
    {
        public ProcessExecutionContextExtensions _context;
        public _01_GuardarMensaje(ProcessExecutionContextExtensions context)
        {
            _context = context;
        }

        public async Task Process(UserQuery request, Respuesta<string> response, CancellationToken cancellationToken)
        {
            _context.TryAdd("db", request.Usuario);

            await Task.CompletedTask;
        }
    }
}

using UnAplausoParaTi.Application.Common;
using System.Text.RegularExpressions;

namespace UnAplausoParaTi.Application.Sesion.Queries.Processor.Preprocessor
{
    public class _01_EliminarCaracteresEspeciales 
    {
        public ProcessExecutionContextExtensions _context;
        public _01_EliminarCaracteresEspeciales(ProcessExecutionContextExtensions context)
        {
            _context = context;
        }
        public async Task Process(UserQuery request, CancellationToken cancellationToken)
        {
            request.Usuario = await LimpiarTexto(request.Usuario);

            _context.TryAdd("usuario", request.Usuario);
            await Task.CompletedTask;
        }

        public async Task<string> LimpiarTexto(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            string limpio = Regex.Replace(input, @"[^a-zA-ZáéíóúÁÉÍÓÚñÑ]", "");

            return limpio;
        }
    }
}

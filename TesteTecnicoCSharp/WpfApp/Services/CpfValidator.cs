using System.Linq;

namespace WpfApp.Services
{
    public static class CpfValidator
    {
        public static string SomenteNumeros(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
            {
                return string.Empty;
            }

            return new string(cpf.Where(char.IsDigit).ToArray());
        }

        public static bool IsValid(string cpf)
        {
            string numeros = SomenteNumeros(cpf);

            if (numeros.Length != 11)
            {
                return false;
            }

            if (numeros.All(c => c == numeros[0]))
            {
                return false;
            }

            int primeiroDigito = CalcularDigito(numeros.Substring(0, 9), 10);
            int segundoDigito = CalcularDigito(numeros.Substring(0, 9) + primeiroDigito, 11);

            return numeros[9] - '0' == primeiroDigito &&
                   numeros[10] - '0' == segundoDigito;
        }

        public static string Formatar(string cpf)
        {
            string numeros = SomenteNumeros(cpf);
            if (numeros.Length != 11)
            {
                return cpf == null ? string.Empty : cpf.Trim();
            }

            return string.Format(
                "{0}.{1}.{2}-{3}",
                numeros.Substring(0, 3),
                numeros.Substring(3, 3),
                numeros.Substring(6, 3),
                numeros.Substring(9, 2));
        }

        private static int CalcularDigito(string baseCpf, int pesoInicial)
        {
            int soma = 0;
            int peso = pesoInicial;

            foreach (char caractere in baseCpf)
            {
                soma += (caractere - '0') * peso;
                peso--;
            }

            int resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }
    }
}

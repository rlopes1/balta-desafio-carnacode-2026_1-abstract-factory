// DESAFIO: Sistema de Pagamentos Multi-Gateway
// PROBLEMA: Uma plataforma de e-commerce precisa integrar com múltiplos gateways de pagamento
// (PagSeguro, MercadoPago, Stripe) e cada gateway tem componentes específicos (Processador, Validador, Logger)
// O código atual está muito acoplado e dificulta a adição de novos gateways

using System;

namespace DesignPatternChallenge
{
    // Contexto: Sistema de pagamentos que precisa trabalhar com diferentes gateways
    // Cada gateway tem sua própria forma de processar, validar e logar transações
    
    public class PaymentService
    {
        private readonly string _gateway;

        public PaymentService(string gateway)
        {
            _gateway = gateway;
        }

        public void ProcessPayment(decimal amount, string cardNumber)
        {
            // Problema: Switch case gigante para cada gateway
            // Quando adicionar novo gateway, precisa modificar este método

            var factory = PaymentFactoryBuilder.BuildFactory (_gateway);
            var checkout = new CheckoutService(factory);
            checkout.ProcessPayment(amount, cardNumber);
            
        }
    }

    //Abstract Factory
    public interface IPaymentProviderFactory
    {
        IValidateService CreateValidateService();
        IProcessService CreateProcessService();
        ILoggerService CreateLoggerService();
    }



    //Abstract Products
    public interface IValidateService
    {
        bool ValidateCard(string cardNumber);
    }

    public interface IProcessService
    {
        string ProcessTransaction(decimal amount, string cardNumber);
    }

    public interface ILoggerService
    {
        void Log(string message);
    }



    // Componentes do PagSeguro
    public class PagSeguroValidator : IValidateService
    {
        public bool ValidateCard(string cardNumber) 
        {
            Console.WriteLine("PagSeguro: Validando cartão...");
            return cardNumber.Length == 16;
        }
    }

    public class PagSeguroProcessor : IProcessService
    {
        public string ProcessTransaction(decimal amount, string cardNumber)
        {
            Console.WriteLine($"PagSeguro: Processando R$ {amount}...");
            return $"PAGSEG-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
        
    public class PagSeguroLogger : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[PagSeguro Log] {DateTime.Now}: {message}");
        }
    }

    // Componentes do MercadoPago
    public class MercadoPagoValidator : IValidateService
    {
        public bool ValidateCard(string cardNumber)
        {
            Console.WriteLine("MercadoPago: Validando cartão...");
            return cardNumber.Length == 16 && cardNumber.StartsWith("5");
        }
    }

    public class MercadoPagoProcessor : IProcessService
    {
        public string ProcessTransaction(decimal amount, string cardNumber)
        {
            Console.WriteLine($"MercadoPago: Processando R$ {amount}...");
            return $"MP-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }

    public class MercadoPagoLogger : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[MercadoPago Log] {DateTime.Now}: {message}");
        }
    }

    // Componentes do Stripe
    public class StripeValidator : IValidateService
    {
        public bool ValidateCard(string cardNumber)
        {
            Console.WriteLine("Stripe: Validando cartão...");
            return cardNumber.Length == 16 && cardNumber.StartsWith("4");
        }
    }

    public class StripeProcessor : IProcessService
    {
        public string ProcessTransaction(decimal amount, string cardNumber)
        {
            Console.WriteLine($"Stripe: Processando ${amount}...");
            return $"STRIPE-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }

    public class StripeLogger : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[Stripe Log] {DateTime.Now}: {message}");
        }
    }

    // Concrete Factories
    public class PagSeguroFactory : IPaymentProviderFactory
    {
        public IValidateService CreateValidateService() => new PagSeguroValidator();
        public IProcessService CreateProcessService() => new PagSeguroProcessor();
        public ILoggerService CreateLoggerService() => new PagSeguroLogger();
    }

    public class MercadoPagoFactory : IPaymentProviderFactory
    {
        public IValidateService CreateValidateService() => new MercadoPagoValidator();
        public IProcessService CreateProcessService() => new MercadoPagoProcessor();
        public ILoggerService CreateLoggerService() => new MercadoPagoLogger();
    }

    public class StripeFactory : IPaymentProviderFactory
    {
        public IValidateService CreateValidateService() => new StripeValidator();
        public IProcessService CreateProcessService() => new StripeProcessor();
        public ILoggerService CreateLoggerService() => new StripeLogger();
    }


    // Factory Builder
    public static class PaymentFactoryBuilder
    {
        public static IPaymentProviderFactory BuildFactory(string gateway)
        {           
            return gateway.ToLower() switch
            {
                "pagseguro" => new PagSeguroFactory(),
                "mercadopago" => new MercadoPagoFactory(),
                "stripe" => new StripeFactory(),
                _ => throw new ArgumentException("Gateway não suportado")
            };
        }
    }

    // Serviço de checkout que utiliza a fábrica para obter os componentes do gateway
    public class CheckoutService
    {
        private readonly IPaymentProviderFactory _factory;
        public CheckoutService(IPaymentProviderFactory factory)
        {
            _factory = factory;
        }
        public void ProcessPayment(decimal amount, string cardNumber)
        {
            var validator = _factory.CreateValidateService();
            if (!validator.ValidateCard(cardNumber))
            {
                Console.WriteLine("Cartão inválido");
                return;
            }
            var processor = _factory.CreateProcessService();
            var result = processor.ProcessTransaction(amount, cardNumber);
            var logger = _factory.CreateLoggerService();
            logger.Log($"Transação processada: {result}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Sistema de Pagamentos ===\n");

            // Problema: Cliente precisa saber qual gateway está usando
            // e o código de processamento está todo acoplado
            var pagSeguroService = new PaymentService("pagseguro");
            pagSeguroService.ProcessPayment(150.00m, "1234567890123456");

            Console.WriteLine();

            var mercadoPagoService = new PaymentService("mercadopago");
            mercadoPagoService.ProcessPayment(200.00m, "5234567890123456");

            Console.WriteLine();

            // Pergunta para reflexão:
            // - Como adicionar um novo gateway sem modificar PaymentService?
            // - Como garantir que todos os componentes de um gateway sejam compatíveis entre si?
            // - Como evitar criar componentes de gateways diferentes acidentalmente?
        }
    }
}

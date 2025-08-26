using AbstraindoCelular.Models;

        Nokia nokia = new Nokia(numero: "12945628064", modelo: "Nokia 3310", imei: "538438407416874", memoria: 32);
        nokia.Ligar();
        nokia.ReceberLigacao();
        nokia.InstalarAplicativo("WhatsApp");

        Iphone iphone = new Iphone(numero: "0987654321", modelo: "iPhone 12", imei: "098765432109876", memoria: 128);
        iphone.Ligar();
        iphone.ReceberLigacao();
        iphone.InstalarAplicativo("Telegram");

        Console.WriteLine($"Nokia - Modelo: {nokia.Modelo}, IMEI: {nokia.Imei}, Memória: {nokia.Memoria}GB, Número: {nokia.Numero}");
        Console.WriteLine($"iPhone - Modelo: {iphone.Modelo}, IMEI: {iphone.Imei}, Memória: {iphone.Memoria}GB, Número: {iphone.Numero}");
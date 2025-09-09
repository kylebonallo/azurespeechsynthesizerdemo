using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

/*
 * This file is heavily based on the Azure Speech Synthesis quickstart sample codebase available on GitHub.
 * https://github.com/Azure-Samples/cognitive-services-speech-sdk/tree/master/quickstart/csharp/dotnet/text-to-speech
 */

Console.WriteLine("Starting up...");

// To support Chinese Characters on Windows platform
if (Environment.OSVersion.Platform == PlatformID.Win32NT)
{
    Console.InputEncoding = System.Text.Encoding.Unicode;
    Console.OutputEncoding = System.Text.Encoding.Unicode;
}

// Uncomment this code to read from local secrets when running in development
var speechServiceKey = "";
var builder = new HostBuilder();
builder
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
           .AddJsonFile($"appsettings.{ctx.HostingEnvironment.EnvironmentName}.json", optional: true)
           .AddEnvironmentVariables();

        //if (ctx.HostingEnvironment.IsDevelopment())
        //{
            // Ensure your entry assembly has <UserSecretsId>...</UserSecretsId> in the .csproj
            cfg.AddUserSecrets<Program>(optional: true);
        //}
    })
    .ConfigureServices((ctx, services) =>
    {
        var serviceProvider = services.BuildServiceProvider();
        var config = serviceProvider.GetService<IConfiguration>();
        speechServiceKey = ctx.Configuration.GetValue<string>("SPEECH_SERVICE_KEY");
    });

var host = builder.Build();

if (string.IsNullOrWhiteSpace(speechServiceKey))
{
    Console.WriteLine("Speech service key not found in environment variables. Please set SPEECH_SERVICE_KEY.");
    return;
}

var config = SpeechConfig.FromEndpoint(new Uri("https://eastus.api.cognitive.microsoft.com/"), speechServiceKey);

config.SpeechSynthesisVoiceName = "en-US-AriaNeural";

var filePathOutputFile = "audio-output.wav";
using var audioConfig = AudioConfig.FromWavFileOutput(filePathOutputFile);
using var synthesizer = new SpeechSynthesizer(config, audioConfig);

Console.WriteLine("Beginning process of speech synthesis.");
string text = File.ReadAllText("TextInput.txt");
var result = await synthesizer.SpeakTextAsync(text);
var audioFileData = result.AudioData; // This file will be output to the /bin/debug/net8.0 folder of the project

// Uncomment this line to write the audio data manually instead of using AudioConfig.FromWavFileOutput
//File.WriteAllBytes(filePathOutputFile, audioFileData);

if (result.Reason == ResultReason.SynthesizingAudioCompleted)
{
    Console.WriteLine($"Speech synthesis completed successfully. File saved to '{filePathOutputFile}'");
}
else if (result.Reason == ResultReason.Canceled)
{
    var cancellation = SpeechSynthesisCancellationDetails.FromResult(result);
    Console.WriteLine($"CANCELED: Reason={cancellation.Reason}");

    if (cancellation.Reason == CancellationReason.Error)
    {
        Console.WriteLine($"CANCELED: ErrorCode={cancellation.ErrorCode}. ErrorDetails=[{cancellation.ErrorDetails}]");
    }
}
#Console application for transforming Text (in a .txt file) into Speech (saved in a .wav file).


# Prerequisites
In order to run this project locally you will need to provision the following Azure resource(s):
- An Azure Speech Service (this can be on the Free tier - which at the time of writing offers 500K characters of free speech synthesis).

# Before running for the first time
- Open the project in Visual Studio, right-click on the Project and select 'Manage User Secrets'.
- Update the secrets.json file so that it looks like this, replacing the placeholder with the Key taken from your Speech Service in Azure:
{
  "SPEECH_SERVICE_KEY": "your_key_here"
}
- Next, open the file 'TextInput.txt' located alongside the Program.cs file in Visual Studio.
- Replace the contents with the text you would like to be synthesized into speech.
- Save this file.
- Run the project locally, the output .WAV file will be saved to the bin directory (e.g. /bin/debug/net8.0/{x}.wav).
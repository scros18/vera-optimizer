# Generate click.wav sound file
$outputPath = "C:\Users\scros\Optimizer\Assets\click.wav"

# WAV file parameters for a subtle, professional click
$sampleRate = 44100
$bitsPerSample = 16
$channels = 1
$durationSeconds = 0.035
$numSamples = [int]($sampleRate * $durationSeconds)
$dataSize = $numSamples * $channels * ($bitsPerSample / 8)

# Create file stream
$fs = [System.IO.File]::Create($outputPath)
$bw = New-Object System.IO.BinaryWriter($fs)

# Write WAV header
$bw.Write([char[]]('R','I','F','F'))
$bw.Write([int32](36 + $dataSize))
$bw.Write([char[]]('W','A','V','E'))

# Format chunk
$bw.Write([char[]]('f','m','t',' '))
$bw.Write([int32]16)
$bw.Write([int16]1) # PCM
$bw.Write([int16]$channels)
$bw.Write([int32]$sampleRate)
$bw.Write([int32]($sampleRate * $channels * ($bitsPerSample / 8)))
$bw.Write([int16]($channels * ($bitsPerSample / 8)))
$bw.Write([int16]$bitsPerSample)

# Data chunk
$bw.Write([char[]]('d','a','t','a'))
$bw.Write([int32]$dataSize)

# Generate waveform - short, punchy click with quick decay
$PI = [Math]::PI
for ($i = 0; $i -lt $numSamples; $i++) {
    $t = $i / $sampleRate
    
    # Mix of frequencies for a nice "click" sound
    $frequency1 = 1200
    $frequency2 = 2400
    $frequency3 = 600
    
    # Very fast exponential decay for crisp, non-intrusive click
    $envelope = [Math]::Exp(-$t * 180)
    
    # Mix the frequencies
    $sample = 0.4 * [Math]::Sin(2 * $PI * $frequency1 * $t) +
              0.3 * [Math]::Sin(2 * $PI * $frequency2 * $t) +
              0.3 * [Math]::Sin(2 * $PI * $frequency3 * $t)
    
    $sample *= $envelope * 0.25  # Keep it subtle (25% max amplitude)
    
    # Convert to 16-bit PCM
    $sampleValue = [int16]($sample * 32767)
    $bw.Write($sampleValue)
}

$bw.Close()
$fs.Close()

Write-Host "Click sound generated successfully at: $outputPath" -ForegroundColor Green

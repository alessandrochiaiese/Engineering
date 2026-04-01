$assets = @(
    # @{
    #     Name = "pose-model.onnx"
    #     Url = "https://example.com/models/pose-model.onnx"
    #     Out = ".\Models\pose-model.onnx"
    # },
    # @{
    #     Name = "image-classifier.onnx"
    #     Url = "https://example.com/models/image-classifier.onnx"
    #     Out = ".\Models\image-classifier.onnx"
    # },
    @{
        Name = "mnist_test_10.csv"
        Url = "https://github.com/makeyourownneuralnetwork/makeyourownneuralnetwork/blob/master/mnist_dataset/mnist_test_10.csv"
        Out = ".\Network\Problems\data\mnist_test_10.csv"
    },
    @{
        Name = "mnist_train_100.csv"
        Url = "https://github.com/makeyourownneuralnetwork/makeyourownneuralnetwork/blob/master/mnist_dataset/mnist_train_100.csv"
        Out = ".\Network\Problems\data\mnist_train_100.csv"
    },
    @{
        Name = "GoogleNews-vectors-negative300.bin.gz"
        Url = "https://drive.usercontent.google.com/open?id=0B7XkCwpI5KDYNlNUTTlSS21pQmM&authuser=0"
        Out = ".\Network\Methods\UnsuperevisedLearning\ShallowLearning\Word2Vec\Vectors.bin"
    }
    

)

foreach ($a in $assets) {
    $dir = Split-Path $a.Out -Parent
    if (!(Test-Path $dir)) {
        New-Item -ItemType Directory -Force -Path $dir | Out-Null
    }

    if (!(Test-Path $a.Out)) {
        Write-Host "Downloading $($a.Name)..."
        Invoke-WebRequest -Uri $a.Url -OutFile $a.Out
    } else {
        Write-Host "$($a.Name) already exists"
    }
}
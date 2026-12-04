#!/bin/bash

cd Benday.Presentation.DemoApp

dotnet build -t:Run -f net11.0-ios -p:RuntimeIdentifier=ios-arm64 -p:_DeviceName=00008130-0005443E2011401C

# pop back to original directory
cd -

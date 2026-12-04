#!/bin/bash

cd Benday.Presentation.DemoApp

dotnet build -t:Run -f net11.0-ios -p:_DeviceName=:v2:udid=7B0EA7AD-BC48-46B7-9D8E-27F6B3329DD3

# pop back to original directory
cd -

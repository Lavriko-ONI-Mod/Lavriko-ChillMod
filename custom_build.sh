#!/bin/bash

# Configuration
MOD_NAME="ChillMod"
GAME_MANAGED_PATH="C:\Program Files (x86)\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed"
IL_REPACK_VERSION="2.0.27"
IL_REPACK_PATH="C:/Users/Admin/.nuget/packages/ilrepack/$IL_REPACK_VERSION/tools/ILRepack.exe"

echo "Building $MOD_NAME"

dotnet build ./ChillMod/ChillMod.csproj --configuration Release

if [ $? -ne 0 ]; then
    echo "!dotnet build failed!"
    exit 1
fi

if [ ! -d "build" ]; then
    mkdir "build"
else
    rm -rf build/*
fi

echo "Copying contents to build folder"
cp ChillMod/bin/Release/net48/* build/
cp "C:/Projects/CSharp/ONIMods/build/PLib.dll" build/

echo "ILRepacking"
"$IL_REPACK_PATH" \
    /out:build/$MOD_NAME.dll \
    /lib:"$GAME_MANAGED_PATH" \
    build/$MOD_NAME.dll build/PLib.dll

if [ $? -ne 0 ]; then
    echo "!ILRepack failed!"
    exit 1
fi

echo "Cleaning up extra build files"
find build -type f -name '*.dll' ! -name "$MOD_NAME.dll" -delete
find build -type f -name '*.pdb' ! -name "$MOD_NAME.pdb" -delete

echo "copying mod.yaml and mod_info.yaml"
cp mod.yaml build/
cp mod_info.yaml build/

echo ""
echo "Build SUCCEEDED!"
echo ""

MODS_DIR="$USERPROFILE\Documents\Klei\OxygenNotIncluded\mods\local"

echo "Copying mod to mods/local"

if [ ! -d "$MODS_DIR\\lavriko_chillmod" ]; then
  mkdir "$MODS_DIR\\lavriko_chillmod"
else
  echo "mods\\local\\lavriko_chillmod dir is already present"
  echo "Clearing mods\\local\\lavriko_chillmod directory"
  rm -rf "$MODS_DIR\\lavriko_chillmod"
  mkdir "$MODS_DIR\\lavriko_chillmod"
fi

cp -r build/* $MODS_DIR\\lavriko_chillmod

echo "Copying done!"
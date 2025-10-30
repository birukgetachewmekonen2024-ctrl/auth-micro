#!/bin/bash

# This script generates the gRPC C# files from the proto definitions.

PROTO_DIR="./src/AuthService.Api/grpc/protos"
OUT_DIR="./src/AuthService.Api/Grpc"

# Create output directory if it doesn't exist
mkdir -p $OUT_DIR

# Generate C# files from proto files
protoc -I=$PROTO_DIR --csharp_out=$OUT_DIR --grpc_out=$OUT_DIR --plugin=protoc-gen-grpc=$(which grpc_csharp_plugin) $PROTO_DIR/auth.proto

echo "gRPC C# files generated successfully."
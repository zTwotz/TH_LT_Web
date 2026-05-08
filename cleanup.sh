#!/bin/bash

# =================================================================
# Script: cleanup.sh
# Description: Dọn dẹp các file rác và file build của .NET project
# Usage: ./cleanup.sh
# Author: Antigravity AI
# =================================================================

echo "🚀 Đang bắt đầu dọn dẹp project..."

# 1. Xóa các thư mục bin và obj (đệ quy)
echo "📁 Đang xóa các thư mục bin/ và obj/..."
find . -type d -name "bin" -exec rm -rf {} +
find . -type d -name "obj" -exec rm -rf {} +

# 2. Xóa thư mục ẩn của Visual Studio
echo "🔍 Đang xóa thư mục .vs/..."
rm -rf .vs/

# 3. Xóa các file ẩn của macOS
echo "🍏 Đang xóa các file .DS_Store..."
find . -name ".DS_Store" -type f -delete

# 4. Thông báo hoàn tất
echo "✨ Đã dọn dẹp xong! Project của bạn bây giờ đã cực kỳ gọn nhẹ."
echo "💡 Bạn có thể chạy 'dotnet run' để build lại project bất cứ lúc nào."

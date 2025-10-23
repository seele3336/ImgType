#pragma once
#include"ImageConverter.h"


// cv::Mat转换为ImgType
ImgType matToImgType(const cv::Mat& mat) {
    // 1. 校验输入cv::Mat的合法性
    if (mat.empty()) {
        throw std::invalid_argument("matToImgType: 输入cv::Mat为空");
    }
    if (mat.type() != CV_8UC1 && mat.type() != CV_8UC3) {
        throw std::invalid_argument("");
    }
    if (mat.rows <= 0 || mat.cols <= 0) {
        throw std::invalid_argument("");
    }

    // 2. 初始化ImgType成员
    ImgType img;
    img.height = mat.rows;
    img.width = mat.cols;
    img.channels = mat.channels();
    size_t dataSize = static_cast<size_t>(img.width) * img.height * img.channels;

#if 1
    // 3. 分配内存（若失败，new会抛出std::bad_alloc）
    unsigned char* tempData = nullptr;
    try {
        tempData = new unsigned char[dataSize];  // 内存分配失败时抛出异常
    }
    catch (const std::bad_alloc& e) {
        throw std::runtime_error("matToImgType: 内存分配失败: " + std::string(e.what()));
    }
#else
    unsigned char* tempData = nullptr;
    // 用LocalAlloc分配内存（与C#的AllocHGlobal兼容）
    tempData = static_cast<unsigned char*>(::LocalAlloc(LPTR, dataSize));
    if (tempData == nullptr) {
        throw std::bad_alloc();  // 分配失败
    }
#endif 
    // 4. 处理通道顺序（BGR→RGB，确保与C#端匹配）
    cv::Mat tempMat;
    if (img.channels == 3) {
        //cv::cvtColor(mat, tempMat, cv::COLOR_BGR2RGB);  // 转换失败会抛出异常（如尺寸不匹配）
        tempMat = mat;
    }
    else {
        tempMat = mat;
    }

    // 5. 拷贝数据（校验数据长度是否匹配）
    if (tempMat.total() * tempMat.elemSize() != dataSize) {
        delete[] tempData;  // 释放已分配的内存
        throw std::runtime_error("matToImgType: 数据长度不匹配，拷贝失败");
    }
    std::memcpy(tempData, tempMat.data, dataSize);

    // 6. 所有步骤成功，赋值data指针
    img.data = tempData;
    return img;
}

bool isConversionSuccess(const ImgType& img, const cv::Mat& originalMat) {
    // 条件1：ImgType的基础成员有效
    if (img.width <= 0 || img.height <= 0 || (img.channels != 1 && img.channels != 3)) {
        return false;
    }
    // 条件2：data指针非空（内存分配成功）
    if (img.data == nullptr) {
        return false;
    }
    // 条件3：宽高通道数与原始mat一致（排除转换过程中的篡改）
    if (img.width != originalMat.cols || img.height != originalMat.rows || img.channels != originalMat.channels()) {
        return false;
    }
    // 条件4：数据内容一致（可选，用于关键场景的严格校验）
    size_t dataSize = static_cast<size_t>(img.width) * img.height * img.channels;
    cv::Mat tempMat;
    if (img.channels == 3) {
        cv::cvtColor(originalMat, tempMat, cv::COLOR_BGR2RGB);  // 与转换时的通道处理一致
    }
    else {
        tempMat = originalMat;
    }
    // 比较每个字节（性能较低，建议仅在调试或关键步骤使用）
    if (std::memcmp(img.data, tempMat.data, dataSize) != 0) {
        return false;
    }
    return true;
}


/**
 * 将ImgType转换为cv::Mat
 * @param img 输入的ImgType对象
 * @return 转换后的cv::Mat（自动处理数据复制和通道类型）
 */
cv::Mat imgTypeToMat(const ImgType& img) {
    if (img.data == nullptr) {
        throw std::invalid_argument("ImgType数据指针为空");
    }
    if (img.width <= 0 || img.height <= 0) {
        throw std::invalid_argument("ImgType尺寸无效");
    }
    if (img.channels != 1 && img.channels != 3) {
        throw std::invalid_argument("只支持1或3通道的ImgType");
    }

    int matType = (img.channels == 1) ? CV_8UC1 : CV_8UC3;
    cv::Mat mat(img.height, img.width, matType);

    size_t rowSize = static_cast<size_t>(img.width) * img.channels;
    for (int i = 0; i < img.height; ++i) {
        const unsigned char* srcRow = img.data + i * rowSize;
        unsigned char* dstRow = mat.ptr<unsigned char>(i);
        std::memcpy(dstRow, srcRow, rowSize);
    }

    return mat;
}


#pragma once
#include"Head.h"

cv::Mat imgTypeToMat(const ImgType& img);


ImgType matToImgType(const cv::Mat& mat);

bool isConversionSuccess(const ImgType& img, const cv::Mat& originalMat);
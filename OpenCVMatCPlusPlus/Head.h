#pragma once
#include<opencv2/opencv.hpp>
using namespace cv;
using namespace std;
#pragma pack(push,1)
struct ImgType
{
	int height;
	int width;
	int channels;
	unsigned char* data;
}; 

#pragma pack(pop)



void colorTogray(const ImgType& src, ImgType& output);

void  FreeImgTypeData(unsigned char* data);
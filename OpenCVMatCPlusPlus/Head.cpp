#include "Head.h"
#include "ImageConverter.h"
void colorTogray(const ImgType& src, ImgType& output)
{
	Mat img= imgTypeToMat(src);
	//Mat dst;
	//cvtColor(img, dst, COLOR_BGR2GRAY);

	////matToImgType(dst, output);
	output = matToImgType(img);

	bool ret = isConversionSuccess(output, img);
}

void  FreeImgTypeData(unsigned char* data) {
	delete[] data;  // 用C++的delete[]释放new分配的内存
}

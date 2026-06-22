// See https://aka.ms/new-console-template for more information

byte mByte = 1;
short mShort = 1;
int mInt = 1;
long mLong = 444444444444444;
sbyte mSByte = -10;
ushort mUShort = 10;
uint mUInt = 20;
ulong mULong = 4444444444444444;
char mChar = 'A';

float mFloat = 1.2f;
double mDouble = 1.30;
decimal mDecimal = 10000000000000;
bool mBool = true;

string space = " ";

Console.WriteLine(mByte + space + mShort + space + mInt + space + mLong + space + mSByte + space + mUShort + space + mUInt + space + mULong);
Console.WriteLine(mChar + space + mFloat + space + mDouble + space + mDecimal + space + mBool);


mByte = 2;
mShort = 45;
mInt = 54;
mLong = 700_000_000_000;
mSByte = -60;
mUShort = 80;
mUInt = 27;
mULong = 4444;
mChar = 'B';

mFloat = 8.02f;
mDouble = 9.0;
mDecimal = 9000000000;
mBool = false;

space = " ";

Console.WriteLine(mByte + space + mShort + space + mInt + space + mLong + space + mSByte + space + mUShort + space + mUInt + space + mULong);
Console.WriteLine(mChar + space + mFloat + space + mDouble + space + mDecimal + space + mBool);
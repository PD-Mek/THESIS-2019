
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace _DCubeNoGimbalLock
{
    class Math3D
    {
        const double PIOVER180 = Math.PI / 180.0;

        public class Vector3D
        {
            public float x;
            public float y;
            public float z;

            public Vector3D(int _x, int _y, int _z)
            {
                x = _x;
                y = _y;
                z = _z;
            }

            public Vector3D(double _x, double _y, double _z)
            {
                x = (float)_x;
                y = (float)_y;
                z = (float)_z;
            }

            public Vector3D(float _x, float _y, float _z)
            {
                x = _x;
                y = _y;
                z = _z;
            }

            public Vector3D()
            {
            }

            public override string ToString()
            {
                return "(" + x.ToString() + ", " + y.ToString() + ", " + z.ToString() + ")";
            }
        }

        internal class Camera
        {
            public Vector3D position = new Vector3D();
        }

        public class Cube
        {
            //Cube face, has four points, 3D and 2D
            internal class Face : IComparable<Face>
            {
                public enum Side
                {
                    Front,
                    Back,
                    Left,
                    Right,

                    Front2,
                    Back2,
                    Left2,
                    Right2,

                    Front3,
                    Back3,
                    Left3,
                    Right3,

                    Front4,
                    Back4,
                    Left4,
                    Right4,

                    Front5,
                    Back5,
                    Left5,
                    Right5,

                    Front6,
                    Back6,
                    Left6,
                    Right6,

                    Front7,
                    Back7,
                    Left7,
                    Right7,

                    Front8,
                    Back8,
                    Left8,
                    Right8,

                    Front9,
                    Back9,
                    Left9,
                    Right9,

                    Front10,
                    Back10,
                    Left10,
                    Right10,
                    Top10,
                    Bottom10,

                    Front11,
                    Back11,
                    Left11,
                    Right11,
                    Top11,
                    Bottom11,





                }

                public PointF[] Corners2D;
                public Vector3D[] Corners3D;
                public Vector3D Center;
                public Side CubeSide;

                
                public int CompareTo(Face otherFace)
                {
                    return (int)(this.Center.z - otherFace.Center.z); //In order of which is closest to the screen
                }
            }

            public int width = 0;
            public int height = 0;
            public int depth = 0;

            float xRotation = 0.0f;
            float yRotation = 0.0f;
            float zRotation = 0.0f;

            bool radioButton1 = true;
            bool radioButton2 = false;
           
            bool ring0 ;
            bool ring1 ;
            bool checkbox1 = false;
            bool drawWires = false;
            bool fillFront;
            bool fillBack;
            bool fillLeft;
            bool fillRight;
            bool fillTop;
            bool fillBottom;

            Vector3D cubeOrigin;

            Face[] faces;

            public float RotateX
            {
                get { return xRotation; }
                set
                {
                    //rotate the difference between this rotation and last rotation
                    RotateCubeX(value - xRotation);
                    xRotation = value;
                }
            }

            public float RotateY
            {
                get { return yRotation; }
                set
                {
                    RotateCubeY(value - yRotation);
                    yRotation = value;
                }
            }

            public float RotateZ
            {
                get { return zRotation; }
                set
                {
                    RotateCubeZ(value - zRotation);
                    zRotation = value;
                }
            }
            public bool CheckBox1
            {
                get { return checkbox1; }
                set { checkbox1 = value; }
            }

            public bool DrawWires
            {
                get { return drawWires; }
                set { drawWires = value; }
            }
            public bool FillFront
            {
                get { return fillFront; }
                set { fillFront = value; }
            }
            public bool FillBack
            {
                get { return fillBack; }
                set { fillBack = value; }
            }
            public bool FillLeft
            {
                get { return fillLeft; }
                set { fillLeft = value; }
            }
            public bool FillRight
            {
                get { return fillRight; }
                set { fillRight = value; }
            }
            public bool FillTop
            {
                get { return fillTop; }
                set { fillTop = value; }
            }
            public bool FillBottom
            {
                get { return fillBottom; }
                set { fillBottom = value; }
            }
            public bool RadioButton1
            {
                get { return radioButton1; }
                set { radioButton1 = value; }
            }
            public bool RadioButton2
            {
                get { return radioButton2; }
                set { radioButton2 = value; }
            }


           

            
            public Cube(int side)
            {
                width = side;
                height = side;
                depth = side;
                cubeOrigin = new Math3D.Vector3D(width / 2, height / 2, depth / 2);




                if (radioButton1)
                {
                    InitializeCube();
                    ring0 = true;
                    ring1 = false;
                }
                else if (radioButton2)
                {
                    InitializeCube();
                    ring0 = false;
                    ring1 = true;
                }


            }
            public Cube(int side, Vector3D origin)
            {
                width = side;
                height = side;
                depth = side;
                cubeOrigin = origin;


                if (radioButton1)
                {
                    InitializeCube();
                    ring0 = true;
                    ring1 = false;
                }
                 else if (radioButton2)
                {
                    InitializeCube();
                    ring0 = false;
                    ring1 = true;
                }





            }

            public Cube(int Width, int Height, int Depth)
            {
                width = Width;
                height = Height;
                depth = Depth;
                cubeOrigin = new Math3D.Vector3D(2.5 * width, 1.5 * height, depth / 2);



                if (radioButton1)
                {
                    InitializeCube();
                    ring0 = true;
                    ring1 = false;
                }
                else if (radioButton2)
                {
                    InitializeCube();
                    ring0 = false;
                    ring1 = true;
                }




            }

            public Cube(int Width, int Height, int Depth, Vector3D origin)
            {
                width = Width;
                height = Height;
                depth = Depth;
                cubeOrigin = origin;


                
                
                        if (radioButton1)
                         {
                             InitializeCube();
                             ring0 = true;
                             ring1 = false;
                         }
                        else if (radioButton2)
                         {
                             InitializeCube();
                             ring0 = false;
                             ring1 = true;
                         }
                
            
            }


            private void InitializeCube()
            {


                if (RadioButton1)
                {

                    faces = new Face[48]; //cube has 6 faces

                    //Front Face --------------------------------------------


                    faces[0] = new Face();
                    faces[0].CubeSide = Face.Side.Front;
                    faces[0].Corners3D = new Vector3D[4];
                    faces[0].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[0].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[0].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[0].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[0].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[1] = new Face();
                    faces[1].CubeSide = Face.Side.Back;
                    faces[1].Corners3D = new Vector3D[4];
                    faces[1].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[1].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[1].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[1].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[1].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[2] = new Face();
                    faces[2].CubeSide = Face.Side.Right;
                    faces[2].Corners3D = new Vector3D[4];
                    faces[2].Corners3D[0] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[2].Corners3D[1] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[2].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[2].Corners3D[3] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[2].Center = new Vector3D(3.2 * width, 1.5 * height, depth / 2);
                    // ------------------------------------------------------
                    //------
                    faces[3] = new Face();
                    faces[3].CubeSide = Face.Side.Left;
                    faces[3].Corners3D = new Vector3D[4];
                    faces[3].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[3].Corners3D[1] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[3].Corners3D[2] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[3].Corners3D[3] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[3].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //----------2--------------ขวา------------
                    // -------------------------------------------------------
                    faces[4] = new Face();
                    faces[4].CubeSide = Face.Side.Front2;
                    faces[4].Corners3D = new Vector3D[4];
                    faces[4].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[4].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[4].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[4].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[4].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[5] = new Face();
                    faces[5].CubeSide = Face.Side.Back2;
                    faces[5].Corners3D = new Vector3D[4];
                    faces[5].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[5].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[5].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[5].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[5].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[6] = new Face();
                    faces[6].CubeSide = Face.Side.Right2;
                    faces[6].Corners3D = new Vector3D[4];
                    faces[6].Corners3D[0] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[6].Corners3D[1] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[6].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[6].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[6].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[7] = new Face();
                    faces[7].CubeSide = Face.Side.Left2;
                    faces[7].Corners3D = new Vector3D[4];
                    faces[7].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[7].Corners3D[1] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[7].Corners3D[2] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[7].Corners3D[3] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[7].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    //------------ 3 ------------
                    //-------------------------------------------------------
                    faces[8] = new Face();
                    faces[8].CubeSide = Face.Side.Front3;
                    faces[8].Corners3D = new Vector3D[4];
                    faces[8].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[8].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[8].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[8].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[8].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[9] = new Face();
                    faces[9].CubeSide = Face.Side.Back3;
                    faces[9].Corners3D = new Vector3D[4];
                    faces[9].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[9].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[9].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[9].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[9].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[10] = new Face();
                    faces[10].CubeSide = Face.Side.Right3;
                    faces[10].Corners3D = new Vector3D[4];
                    faces[10].Corners3D[0] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[10].Corners3D[1] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[10].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[10].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[10].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[11] = new Face();
                    faces[11].CubeSide = Face.Side.Left3;
                    faces[11].Corners3D = new Vector3D[4];
                    faces[11].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[11].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[11].Corners3D[2] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[11].Corners3D[3] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[11].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //------------ 4 ---------
                    //-------------------------------------------------------
                    faces[12] = new Face();
                    faces[12].CubeSide = Face.Side.Front4;
                    faces[12].Corners3D = new Vector3D[4];
                    faces[12].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[12].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[12].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[12].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[12].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[13] = new Face();
                    faces[13].CubeSide = Face.Side.Back4;
                    faces[13].Corners3D = new Vector3D[4];
                    faces[13].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[13].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[13].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[13].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[13].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[14] = new Face();
                    faces[14].CubeSide = Face.Side.Right4;
                    faces[14].Corners3D = new Vector3D[4];
                    faces[14].Corners3D[0] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[14].Corners3D[1] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[14].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[14].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[14].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[15] = new Face();
                    faces[15].CubeSide = Face.Side.Left4;
                    faces[15].Corners3D = new Vector3D[4];
                    faces[15].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[15].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[15].Corners3D[2] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[15].Corners3D[3] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[15].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //---------- 5--------
                    //-------------------------------------------------------
                    faces[16] = new Face();
                    faces[16].CubeSide = Face.Side.Front5;
                    faces[16].Corners3D = new Vector3D[4];
                    faces[16].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[16].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[16].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[16].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[16].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[17] = new Face();
                    faces[17].CubeSide = Face.Side.Back5;
                    faces[17].Corners3D = new Vector3D[4];
                    faces[17].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[17].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[17].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[17].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[17].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[18] = new Face();
                    faces[18].CubeSide = Face.Side.Right5;
                    faces[18].Corners3D = new Vector3D[4];
                    faces[18].Corners3D[0] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[18].Corners3D[1] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[18].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[18].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[18].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //--------------
                    faces[19] = new Face();
                    faces[19].CubeSide = Face.Side.Left5;
                    faces[19].Corners3D = new Vector3D[4];
                    faces[19].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[19].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[19].Corners3D[2] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[19].Corners3D[3] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[19].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 6 -----------บน------------
                    // -------------------------------------------------------
                    faces[20] = new Face();
                    faces[20].CubeSide = Face.Side.Front6;
                    faces[20].Corners3D = new Vector3D[4];
                    faces[20].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[20].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[20].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[21] = new Face();
                    faces[21].CubeSide = Face.Side.Back6;
                    faces[21].Corners3D = new Vector3D[4];
                    faces[21].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[21].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[21].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[22] = new Face();
                    faces[22].CubeSide = Face.Side.Right6;
                    faces[22].Corners3D = new Vector3D[4];
                    faces[22].Corners3D[0] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[22].Corners3D[1] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[22].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[23] = new Face();
                    faces[23].CubeSide = Face.Side.Left6;
                    faces[23].Corners3D = new Vector3D[4];
                    faces[23].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[23].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[2] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[3] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[23].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -------------------------------------------------------

                    //--------------- 7 ---------
                    //-------------------------------------------------------
                    faces[24] = new Face();
                    faces[24].CubeSide = Face.Side.Front7;
                    faces[24].Corners3D = new Vector3D[4];
                    faces[24].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[24].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[24].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[24].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[24].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[25] = new Face();
                    faces[25].CubeSide = Face.Side.Back7;
                    faces[25].Corners3D = new Vector3D[4];
                    faces[25].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[25].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[25].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[25].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[25].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[26] = new Face();
                    faces[26].CubeSide = Face.Side.Right7;
                    faces[26].Corners3D = new Vector3D[4];
                    faces[26].Corners3D[0] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[26].Corners3D[1] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[26].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[26].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[26].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //---------
                    faces[27] = new Face();
                    faces[27].CubeSide = Face.Side.Left7;
                    faces[27].Corners3D = new Vector3D[4];
                    faces[27].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[27].Corners3D[1] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[27].Corners3D[2] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[27].Corners3D[3] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[27].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 8 ------------
                    //-------------------------------------------------------
                    faces[28] = new Face();
                    faces[28].CubeSide = Face.Side.Front8;
                    faces[28].Corners3D = new Vector3D[4];
                    faces[28].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[28].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[28].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[28].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[28].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[29] = new Face();
                    faces[29].CubeSide = Face.Side.Back8;
                    faces[29].Corners3D = new Vector3D[4];
                    faces[29].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[29].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[29].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[29].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[29].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[30] = new Face();
                    faces[30].CubeSide = Face.Side.Right8;
                    faces[30].Corners3D = new Vector3D[4];
                    faces[30].Corners3D[0] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[30].Corners3D[1] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[30].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[30].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[30].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //-------
                    faces[31] = new Face();
                    faces[31].CubeSide = Face.Side.Left8;
                    faces[31].Corners3D = new Vector3D[4];
                    faces[31].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[31].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[31].Corners3D[2] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[31].Corners3D[3] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[31].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // ------------------------------------------------------

                    //-------------- 9 ---------------
                    //-------------------------------------------------------
                    faces[32] = new Face();
                    faces[32].CubeSide = Face.Side.Front9;
                    faces[32].Corners3D = new Vector3D[4];
                    faces[32].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[32].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[32].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[32].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[32].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[33] = new Face();
                    faces[33].CubeSide = Face.Side.Back9;
                    faces[33].Corners3D = new Vector3D[4];
                    faces[33].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[33].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[33].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[33].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[33].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[34] = new Face();
                    faces[34].CubeSide = Face.Side.Right9;
                    faces[34].Corners3D = new Vector3D[4];
                    faces[34].Corners3D[0] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[34].Corners3D[1] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[34].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[34].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[34].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);

                    faces[35] = new Face();
                    faces[35].CubeSide = Face.Side.Left9;
                    faces[35].Corners3D = new Vector3D[4];
                    faces[35].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[35].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[35].Corners3D[2] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[35].Corners3D[3] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[35].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //--------- 10 -------
                    //------------------------------------------------------------
                    //-
                    faces[36] = new Face();
                    faces[36].CubeSide = Face.Side.Front10;
                    faces[36].Corners3D = new Vector3D[4];
                    faces[36].Corners3D[0] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[36].Corners3D[1] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[36].Corners3D[2] = new Vector3D(2.45 * width, 0.80 * height, 0 * depth);
                    faces[36].Corners3D[3] = new Vector3D(2.55 * width, 0.80 * height, 0 * depth);
                    faces[36].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -------------------------------------------------------

                    //Back Face --------------------------------------------
                    faces[37] = new Face();
                    faces[37].CubeSide = Face.Side.Back10;
                    faces[37].Corners3D = new Vector3D[4];
                    faces[37].Corners3D[0] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[37].Corners3D[1] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[37].Corners3D[2] = new Vector3D(2.45 * width, 0.80 * height, 1 * depth);
                    faces[37].Corners3D[3] = new Vector3D(2.55 * width, 0.80 * height, 1 * depth);
                    faces[37].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[38] = new Face();
                    faces[38].CubeSide = Face.Side.Right10;
                    faces[38].Corners3D = new Vector3D[4];
                    faces[38].Corners3D[0] = new Vector3D(2.55 * width, 0.80 * height, 0 * depth);
                    faces[38].Corners3D[1] = new Vector3D(2.55 * width, 0.80 * height, 1 * depth);
                    faces[38].Corners3D[2] = new Vector3D(2.45 * width, 0.80 * height, 1 * depth);
                    faces[38].Corners3D[3] = new Vector3D(2.45 * width, 0.80 * height, 0 * depth);
                    faces[38].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -----------------------------------------------------
                    faces[39] = new Face();
                    faces[39].CubeSide = Face.Side.Left10;
                    faces[39].Corners3D = new Vector3D[4];
                    faces[39].Corners3D[0] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[39].Corners3D[1] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[39].Corners3D[2] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[39].Corners3D[3] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[39].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------


                    //Top Face --------------------------------------------
                    faces[40] = new Face();
                    faces[40].CubeSide = Face.Side.Top10;
                    faces[40].Corners3D = new Vector3D[4];
                    faces[40].Corners3D[0] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[40].Corners3D[1] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[40].Corners3D[2] = new Vector3D(2.55 * width, 0.80 * height, 1 * depth);
                    faces[40].Corners3D[3] = new Vector3D(2.55 * width, 0.80 * height, 0 * depth);
                    faces[40].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -----------------------------------------------------

                    //Bottom Face --------------------------------------------
                    faces[41] = new Face();
                    faces[41].CubeSide = Face.Side.Bottom10;
                    faces[41].Corners3D = new Vector3D[4];
                    faces[41].Corners3D[0] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[41].Corners3D[1] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[41].Corners3D[2] = new Vector3D(2.45 * width, 0.80 * height, 1 * depth);
                    faces[41].Corners3D[3] = new Vector3D(2.45 * width, 0.80 * height, 0 * depth);
                    faces[41].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    //-------------------------------------------------

                    //----------------- 11 -----------
                    //-------------

                    faces[42] = new Face();
                    faces[42].CubeSide = Face.Side.Front11;
                    faces[42].Corners3D = new Vector3D[4];
                    faces[42].Corners3D[0] = new Vector3D(2.55 * width, 0.43 * height, 0.2 * depth);
                    faces[42].Corners3D[1] = new Vector3D(2.45 * width, 0.43 * height, 0.2 * depth);
                    faces[42].Corners3D[2] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[42].Corners3D[3] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[42].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //Back Face --------------------------------------------
                    faces[43] = new Face();
                    faces[43].CubeSide = Face.Side.Back11;
                    faces[43].Corners3D = new Vector3D[4];
                    faces[43].Corners3D[0] = new Vector3D(2.55 * width, 0.43 * height, 0.8 * depth);
                    faces[43].Corners3D[1] = new Vector3D(2.45 * width, 0.43 * height, 0.8 * depth);
                    faces[43].Corners3D[2] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[43].Corners3D[3] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[43].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // ------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[44] = new Face();
                    faces[44].CubeSide = Face.Side.Right11;
                    faces[44].Corners3D = new Vector3D[4];
                    faces[44].Corners3D[0] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[44].Corners3D[1] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[44].Corners3D[2] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[44].Corners3D[3] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[44].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // ------------------------------------------------------
                    faces[45] = new Face();
                    faces[45].CubeSide = Face.Side.Left11;
                    faces[45].Corners3D = new Vector3D[4];
                    faces[45].Corners3D[0] = new Vector3D(2.55 * width, 0.43 * height, 0.2 * depth);
                    faces[45].Corners3D[1] = new Vector3D(2.55 * width, 0.43 * height, 0.8 * depth);
                    faces[45].Corners3D[2] = new Vector3D(2.45 * width, 0.43 * height, 0.8 * depth);
                    faces[45].Corners3D[3] = new Vector3D(2.45 * width, 0.43 * height, 0.2 * depth);
                    faces[45].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //Top Face --------------------------------------------
                    faces[46] = new Face();
                    faces[46].CubeSide = Face.Side.Top11;
                    faces[46].Corners3D = new Vector3D[4];
                    faces[46].Corners3D[0] = new Vector3D(2.55 * width, 0.43 * height, 0.2 * depth);
                    faces[46].Corners3D[1] = new Vector3D(2.55 * width, 0.43 * height, 0.8 * depth);
                    faces[46].Corners3D[2] = new Vector3D(2.65 * width, 0.55 * height, 1.35 * depth);
                    faces[46].Corners3D[3] = new Vector3D(2.65 * width, 0.55 * height, -0.35 * depth);
                    faces[46].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -----------------------------------------------------

                    //Bottom Face --------------------------------------------
                    faces[47] = new Face();
                    faces[47].CubeSide = Face.Side.Bottom11;
                    faces[47].Corners3D = new Vector3D[4];
                    faces[47].Corners3D[0] = new Vector3D(2.45 * width, 0.43 * height, 0.2 * depth);
                    faces[47].Corners3D[1] = new Vector3D(2.45 * width, 0.43 * height, 0.8 * depth);
                    faces[47].Corners3D[2] = new Vector3D(2.35 * width, 0.55 * height, 1.35 * depth);
                    faces[47].Corners3D[3] = new Vector3D(2.35 * width, 0.55 * height, -0.35 * depth);
                    faces[47].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //--------------------------------
                    ring0 = true;
                    ring1 = false;
                }
                else if (radioButton2)
                {
                    faces = new Face[36]; //cube has 6 faces

                    //Front Face --------------------------------------------


                    faces[0] = new Face();
                    faces[0].CubeSide = Face.Side.Front;
                    faces[0].Corners3D = new Vector3D[4];
                    faces[0].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[0].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[0].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[0].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[0].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[1] = new Face();
                    faces[1].CubeSide = Face.Side.Back;
                    faces[1].Corners3D = new Vector3D[4];
                    faces[1].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[1].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[1].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[1].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[1].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[2] = new Face();
                    faces[2].CubeSide = Face.Side.Right;
                    faces[2].Corners3D = new Vector3D[4];
                    faces[2].Corners3D[0] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[2].Corners3D[1] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[2].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[2].Corners3D[3] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[2].Center = new Vector3D(3.2 * width, 1.5 * height, depth / 2);
                    // ------------------------------------------------------
                    //------
                    faces[3] = new Face();
                    faces[3].CubeSide = Face.Side.Left;
                    faces[3].Corners3D = new Vector3D[4];
                    faces[3].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[3].Corners3D[1] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[3].Corners3D[2] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[3].Corners3D[3] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[3].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //----------2--------------ขวา------------
                    // -------------------------------------------------------
                    faces[4] = new Face();
                    faces[4].CubeSide = Face.Side.Front2;
                    faces[4].Corners3D = new Vector3D[4];
                    faces[4].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[4].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[4].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[4].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[4].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[5] = new Face();
                    faces[5].CubeSide = Face.Side.Back2;
                    faces[5].Corners3D = new Vector3D[4];
                    faces[5].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[5].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[5].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[5].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[5].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[6] = new Face();
                    faces[6].CubeSide = Face.Side.Right2;
                    faces[6].Corners3D = new Vector3D[4];
                    faces[6].Corners3D[0] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[6].Corners3D[1] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[6].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[6].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[6].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[7] = new Face();
                    faces[7].CubeSide = Face.Side.Left2;
                    faces[7].Corners3D = new Vector3D[4];
                    faces[7].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[7].Corners3D[1] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[7].Corners3D[2] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[7].Corners3D[3] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[7].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    //------------ 3 ------------
                    //-------------------------------------------------------
                    faces[8] = new Face();
                    faces[8].CubeSide = Face.Side.Front3;
                    faces[8].Corners3D = new Vector3D[4];
                    faces[8].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[8].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[8].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[8].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[8].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[9] = new Face();
                    faces[9].CubeSide = Face.Side.Back3;
                    faces[9].Corners3D = new Vector3D[4];
                    faces[9].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[9].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[9].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[9].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[9].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[10] = new Face();
                    faces[10].CubeSide = Face.Side.Right3;
                    faces[10].Corners3D = new Vector3D[4];
                    faces[10].Corners3D[0] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[10].Corners3D[1] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[10].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[10].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[10].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[11] = new Face();
                    faces[11].CubeSide = Face.Side.Left3;
                    faces[11].Corners3D = new Vector3D[4];
                    faces[11].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[11].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[11].Corners3D[2] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[11].Corners3D[3] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[11].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //------------ 4 ---------
                    //-------------------------------------------------------
                    faces[12] = new Face();
                    faces[12].CubeSide = Face.Side.Front4;
                    faces[12].Corners3D = new Vector3D[4];
                    faces[12].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[12].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[12].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[12].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[12].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[13] = new Face();
                    faces[13].CubeSide = Face.Side.Back4;
                    faces[13].Corners3D = new Vector3D[4];
                    faces[13].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[13].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[13].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[13].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[13].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[14] = new Face();
                    faces[14].CubeSide = Face.Side.Right4;
                    faces[14].Corners3D = new Vector3D[4];
                    faces[14].Corners3D[0] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[14].Corners3D[1] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[14].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[14].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[14].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[15] = new Face();
                    faces[15].CubeSide = Face.Side.Left4;
                    faces[15].Corners3D = new Vector3D[4];
                    faces[15].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[15].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[15].Corners3D[2] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[15].Corners3D[3] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[15].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //---------- 5--------
                    //-------------------------------------------------------
                    faces[16] = new Face();
                    faces[16].CubeSide = Face.Side.Front5;
                    faces[16].Corners3D = new Vector3D[4];
                    faces[16].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[16].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[16].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[16].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[16].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[17] = new Face();
                    faces[17].CubeSide = Face.Side.Back5;
                    faces[17].Corners3D = new Vector3D[4];
                    faces[17].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[17].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[17].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[17].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[17].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[18] = new Face();
                    faces[18].CubeSide = Face.Side.Right5;
                    faces[18].Corners3D = new Vector3D[4];
                    faces[18].Corners3D[0] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[18].Corners3D[1] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[18].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[18].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[18].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //--------------
                    faces[19] = new Face();
                    faces[19].CubeSide = Face.Side.Left5;
                    faces[19].Corners3D = new Vector3D[4];
                    faces[19].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[19].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[19].Corners3D[2] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[19].Corners3D[3] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[19].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 6 -----------บน------------
                    // -------------------------------------------------------
                    faces[20] = new Face();
                    faces[20].CubeSide = Face.Side.Front6;
                    faces[20].Corners3D = new Vector3D[4];
                    faces[20].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[20].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[20].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[21] = new Face();
                    faces[21].CubeSide = Face.Side.Back6;
                    faces[21].Corners3D = new Vector3D[4];
                    faces[21].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[21].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[21].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[22] = new Face();
                    faces[22].CubeSide = Face.Side.Right6;
                    faces[22].Corners3D = new Vector3D[4];
                    faces[22].Corners3D[0] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[22].Corners3D[1] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[22].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[23] = new Face();
                    faces[23].CubeSide = Face.Side.Left6;
                    faces[23].Corners3D = new Vector3D[4];
                    faces[23].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[23].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[2] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[3] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[23].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -------------------------------------------------------

                    //--------------- 7 ---------
                    //-------------------------------------------------------
                    faces[24] = new Face();
                    faces[24].CubeSide = Face.Side.Front7;
                    faces[24].Corners3D = new Vector3D[4];
                    faces[24].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[24].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[24].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[24].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[24].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[25] = new Face();
                    faces[25].CubeSide = Face.Side.Back7;
                    faces[25].Corners3D = new Vector3D[4];
                    faces[25].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[25].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[25].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[25].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[25].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[26] = new Face();
                    faces[26].CubeSide = Face.Side.Right7;
                    faces[26].Corners3D = new Vector3D[4];
                    faces[26].Corners3D[0] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[26].Corners3D[1] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[26].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[26].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[26].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //---------
                    faces[27] = new Face();
                    faces[27].CubeSide = Face.Side.Left7;
                    faces[27].Corners3D = new Vector3D[4];
                    faces[27].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[27].Corners3D[1] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[27].Corners3D[2] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[27].Corners3D[3] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[27].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 8 ------------
                    //-------------------------------------------------------
                    faces[28] = new Face();
                    faces[28].CubeSide = Face.Side.Front8;
                    faces[28].Corners3D = new Vector3D[4];
                    faces[28].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[28].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[28].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[28].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[28].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[29] = new Face();
                    faces[29].CubeSide = Face.Side.Back8;
                    faces[29].Corners3D = new Vector3D[4];
                    faces[29].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[29].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[29].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[29].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[29].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[30] = new Face();
                    faces[30].CubeSide = Face.Side.Right8;
                    faces[30].Corners3D = new Vector3D[4];
                    faces[30].Corners3D[0] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[30].Corners3D[1] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[30].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[30].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[30].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //-------
                    faces[31] = new Face();
                    faces[31].CubeSide = Face.Side.Left8;
                    faces[31].Corners3D = new Vector3D[4];
                    faces[31].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[31].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[31].Corners3D[2] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[31].Corners3D[3] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[31].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // ------------------------------------------------------

                    //-------------- 9 ---------------
                    //-------------------------------------------------------
                    faces[32] = new Face();
                    faces[32].CubeSide = Face.Side.Front9;
                    faces[32].Corners3D = new Vector3D[4];
                    faces[32].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[32].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[32].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[32].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[32].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[33] = new Face();
                    faces[33].CubeSide = Face.Side.Back9;
                    faces[33].Corners3D = new Vector3D[4];
                    faces[33].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[33].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[33].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[33].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[33].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[34] = new Face();
                    faces[34].CubeSide = Face.Side.Right9;
                    faces[34].Corners3D = new Vector3D[4];
                    faces[34].Corners3D[0] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[34].Corners3D[1] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[34].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[34].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[34].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);

                    faces[35] = new Face();
                    faces[35].CubeSide = Face.Side.Left9;
                    faces[35].Corners3D = new Vector3D[4];
                    faces[35].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[35].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[35].Corners3D[2] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[35].Corners3D[3] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[35].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------}
                    ring0 = false;
                    ring1 = true;
                }
                // -------------------------------------------------------



                /*
                private void InitializeCube1()
                {


                    //--------------- Half -------------------


                    faces = new Face[36]; //cube has 6 faces

                    //Front Face --------------------------------------------


                    faces[0] = new Face();
                    faces[0].CubeSide = Face.Side.Front;
                    faces[0].Corners3D = new Vector3D[4];
                    faces[0].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[0].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[0].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[0].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[0].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[1] = new Face();
                    faces[1].CubeSide = Face.Side.Back;
                    faces[1].Corners3D = new Vector3D[4];
                    faces[1].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[1].Corners3D[1] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[1].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[1].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[1].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[2] = new Face();
                    faces[2].CubeSide = Face.Side.Right;
                    faces[2].Corners3D = new Vector3D[4];
                    faces[2].Corners3D[0] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[2].Corners3D[1] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[2].Corners3D[2] = new Vector3D(2 * width, 1.60 * height, 1 * depth);
                    faces[2].Corners3D[3] = new Vector3D(2 * width, 1.60 * height, 0 * depth);
                    faces[2].Center = new Vector3D(3.2 * width, 1.5 * height, depth / 2);
                    // ------------------------------------------------------
                    //------
                    faces[3] = new Face();
                    faces[3].CubeSide = Face.Side.Left;
                    faces[3].Corners3D = new Vector3D[4];
                    faces[3].Corners3D[0] = new Vector3D(1.8 * width, 1.35 * height, 0 * depth);
                    faces[3].Corners3D[1] = new Vector3D(1.8 * width, 1.35 * height, 1 * depth);
                    faces[3].Corners3D[2] = new Vector3D(1.8 * width, 1.65 * height, 1 * depth);
                    faces[3].Corners3D[3] = new Vector3D(1.8 * width, 1.65 * height, 0 * depth);
                    faces[3].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //----------2--------------ขวา------------
                    // -------------------------------------------------------
                    faces[4] = new Face();
                    faces[4].CubeSide = Face.Side.Front2;
                    faces[4].Corners3D = new Vector3D[4];
                    faces[4].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[4].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[4].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[4].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[4].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[5] = new Face();
                    faces[5].CubeSide = Face.Side.Back2;
                    faces[5].Corners3D = new Vector3D[4];
                    faces[5].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[5].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[5].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[5].Corners3D[3] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[5].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[6] = new Face();
                    faces[6].CubeSide = Face.Side.Right2;
                    faces[6].Corners3D = new Vector3D[4];
                    faces[6].Corners3D[0] = new Vector3D(3 * width, 1.6 * height, 0 * depth);
                    faces[6].Corners3D[1] = new Vector3D(3 * width, 1.6 * height, 1 * depth);
                    faces[6].Corners3D[2] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[6].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[6].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[7] = new Face();
                    faces[7].CubeSide = Face.Side.Left2;
                    faces[7].Corners3D = new Vector3D[4];
                    faces[7].Corners3D[0] = new Vector3D(3.2 * width, 1.65 * height, 0 * depth);
                    faces[7].Corners3D[1] = new Vector3D(3.2 * width, 1.65 * height, 1 * depth);
                    faces[7].Corners3D[2] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[7].Corners3D[3] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[7].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    //------------ 3 ------------
                    //-------------------------------------------------------
                    faces[8] = new Face();
                    faces[8].CubeSide = Face.Side.Front3;
                    faces[8].Corners3D = new Vector3D[4];
                    faces[8].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[8].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[8].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[8].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[8].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[9] = new Face();
                    faces[9].CubeSide = Face.Side.Back3;
                    faces[9].Corners3D = new Vector3D[4];
                    faces[9].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[9].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[9].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[9].Corners3D[3] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[9].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[10] = new Face();
                    faces[10].CubeSide = Face.Side.Right3;
                    faces[10].Corners3D = new Vector3D[4];
                    faces[10].Corners3D[0] = new Vector3D(3 * width, 1.4 * height, 0 * depth);
                    faces[10].Corners3D[1] = new Vector3D(3 * width, 1.4 * height, 1 * depth);
                    faces[10].Corners3D[2] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[10].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[10].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[11] = new Face();
                    faces[11].CubeSide = Face.Side.Left3;
                    faces[11].Corners3D = new Vector3D[4];
                    faces[11].Corners3D[0] = new Vector3D(3.2 * width, 1.35 * height, 0 * depth);
                    faces[11].Corners3D[1] = new Vector3D(3.2 * width, 1.35 * height, 1 * depth);
                    faces[11].Corners3D[2] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[11].Corners3D[3] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[11].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //------------ 4 ---------
                    //-------------------------------------------------------
                    faces[12] = new Face();
                    faces[12].CubeSide = Face.Side.Front4;
                    faces[12].Corners3D = new Vector3D[4];
                    faces[12].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[12].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[12].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[12].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[12].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[13] = new Face();
                    faces[13].CubeSide = Face.Side.Back4;
                    faces[13].Corners3D = new Vector3D[4];
                    faces[13].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[13].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[13].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[13].Corners3D[3] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[13].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------

                    // -------------------------------------------------------

                    //Right Face --------------------------------------------
                    faces[14] = new Face();
                    faces[14].CubeSide = Face.Side.Right4;
                    faces[14].Corners3D = new Vector3D[4];
                    faces[14].Corners3D[0] = new Vector3D(2.92 * width, 1.22 * height, 0 * depth);
                    faces[14].Corners3D[1] = new Vector3D(2.92 * width, 1.22 * height, 1 * depth);
                    faces[14].Corners3D[2] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[14].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[14].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //----
                    faces[15] = new Face();
                    faces[15].CubeSide = Face.Side.Left4;
                    faces[15].Corners3D = new Vector3D[4];
                    faces[15].Corners3D[0] = new Vector3D(3.08 * width, 1.10 * height, 0 * depth);
                    faces[15].Corners3D[1] = new Vector3D(3.08 * width, 1.10 * height, 1 * depth);
                    faces[15].Corners3D[2] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[15].Corners3D[3] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[15].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);

                    //---------- 5--------
                    //-------------------------------------------------------
                    faces[16] = new Face();
                    faces[16].CubeSide = Face.Side.Front5;
                    faces[16].Corners3D = new Vector3D[4];
                    faces[16].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[16].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[16].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[16].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[16].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[17] = new Face();
                    faces[17].CubeSide = Face.Side.Back5;
                    faces[17].Corners3D = new Vector3D[4];
                    faces[17].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[17].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[17].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[17].Corners3D[3] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[17].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[18] = new Face();
                    faces[18].CubeSide = Face.Side.Right5;
                    faces[18].Corners3D = new Vector3D[4];
                    faces[18].Corners3D[0] = new Vector3D(2.78 * width, 1.08 * height, 0 * depth);
                    faces[18].Corners3D[1] = new Vector3D(2.78 * width, 1.08 * height, 1 * depth);
                    faces[18].Corners3D[2] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[18].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[18].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //--------------
                    faces[19] = new Face();
                    faces[19].CubeSide = Face.Side.Left5;
                    faces[19].Corners3D = new Vector3D[4];
                    faces[19].Corners3D[0] = new Vector3D(2.88 * width, 0.92 * height, 0 * depth);
                    faces[19].Corners3D[1] = new Vector3D(2.88 * width, 0.92 * height, 1 * depth);
                    faces[19].Corners3D[2] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[19].Corners3D[3] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[19].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 6 -----------บน------------
                    // -------------------------------------------------------
                    faces[20] = new Face();
                    faces[20].CubeSide = Face.Side.Front6;
                    faces[20].Corners3D = new Vector3D[4];
                    faces[20].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[20].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[20].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[20].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[21] = new Face();
                    faces[21].CubeSide = Face.Side.Back6;
                    faces[21].Corners3D = new Vector3D[4];
                    faces[21].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[1] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[21].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[21].Corners3D[3] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[21].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[22] = new Face();
                    faces[22].CubeSide = Face.Side.Right6;
                    faces[22].Corners3D = new Vector3D[4];
                    faces[22].Corners3D[0] = new Vector3D(2.6 * width, 1 * height, 0 * depth);
                    faces[22].Corners3D[1] = new Vector3D(2.6 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[2] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[22].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[22].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //------
                    faces[23] = new Face();
                    faces[23].CubeSide = Face.Side.Left6;
                    faces[23].Corners3D = new Vector3D[4];
                    faces[23].Corners3D[0] = new Vector3D(2.65 * width, 0.80 * height, 0 * depth);
                    faces[23].Corners3D[1] = new Vector3D(2.65 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[2] = new Vector3D(2.35 * width, 0.80 * height, 1 * depth);
                    faces[23].Corners3D[3] = new Vector3D(2.35 * width, 0.80 * height, 0 * depth);
                    faces[23].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);
                    // -------------------------------------------------------

                    //--------------- 7 ---------
                    //-------------------------------------------------------
                    faces[24] = new Face();
                    faces[24].CubeSide = Face.Side.Front7;
                    faces[24].Corners3D = new Vector3D[4];
                    faces[24].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[24].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[24].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[24].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[24].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[25] = new Face();
                    faces[25].CubeSide = Face.Side.Back7;
                    faces[25].Corners3D = new Vector3D[4];
                    faces[25].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[25].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[25].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[25].Corners3D[3] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[25].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[26] = new Face();
                    faces[26].CubeSide = Face.Side.Right7;
                    faces[26].Corners3D = new Vector3D[4];
                    faces[26].Corners3D[0] = new Vector3D(2.4 * width, 1 * height, 0 * depth);
                    faces[26].Corners3D[1] = new Vector3D(2.4 * width, 1 * height, 1 * depth);
                    faces[26].Corners3D[2] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[26].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[26].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //---------
                    faces[27] = new Face();
                    faces[27].CubeSide = Face.Side.Left7;
                    faces[27].Corners3D = new Vector3D[4];
                    faces[27].Corners3D[0] = new Vector3D(2.35 * width, 0.8 * height, 0 * depth);
                    faces[27].Corners3D[1] = new Vector3D(2.35 * width, 0.8 * height, 1 * depth);
                    faces[27].Corners3D[2] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[27].Corners3D[3] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[27].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                    //-------------- 8 ------------
                    //-------------------------------------------------------
                    faces[28] = new Face();
                    faces[28].CubeSide = Face.Side.Front8;
                    faces[28].Corners3D = new Vector3D[4];
                    faces[28].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[28].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[28].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[28].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[28].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[29] = new Face();
                    faces[29].CubeSide = Face.Side.Back8;
                    faces[29].Corners3D = new Vector3D[4];
                    faces[29].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[29].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[29].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[29].Corners3D[3] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[29].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[30] = new Face();
                    faces[30].CubeSide = Face.Side.Right8;
                    faces[30].Corners3D = new Vector3D[4];
                    faces[30].Corners3D[0] = new Vector3D(2.22 * width, 1.08 * height, 0 * depth);
                    faces[30].Corners3D[1] = new Vector3D(2.22 * width, 1.08 * height, 1 * depth);
                    faces[30].Corners3D[2] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[30].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[30].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);
                    //-------
                    faces[31] = new Face();
                    faces[31].CubeSide = Face.Side.Left8;
                    faces[31].Corners3D = new Vector3D[4];
                    faces[31].Corners3D[0] = new Vector3D(2.12 * width, 0.92 * height, 0 * depth);
                    faces[31].Corners3D[1] = new Vector3D(2.12 * width, 0.92 * height, 1 * depth);
                    faces[31].Corners3D[2] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[31].Corners3D[3] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[31].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // ------------------------------------------------------

                    //-------------- 9 ---------------
                    //-------------------------------------------------------
                    faces[32] = new Face();
                    faces[32].CubeSide = Face.Side.Front9;
                    faces[32].Corners3D = new Vector3D[4];
                    faces[32].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[32].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[32].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[32].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[32].Center = new Vector3D(2.5 * width, 1.5 * height, 0 * depth);

                    //Back Face --------------------------------------------
                    faces[33] = new Face();
                    faces[33].CubeSide = Face.Side.Back9;
                    faces[33].Corners3D = new Vector3D[4];
                    faces[33].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[33].Corners3D[1] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[33].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[33].Corners3D[3] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[33].Center = new Vector3D(2.5 * width, 1.5 * height, 1 * depth);
                    // -------------------------------------------------------

                    //Left Face --------------------------------------------


                    //Right Face --------------------------------------------
                    faces[34] = new Face();
                    faces[34].CubeSide = Face.Side.Right9;
                    faces[34].Corners3D = new Vector3D[4];
                    faces[34].Corners3D[0] = new Vector3D(2.08 * width, 1.22 * height, 0 * depth);
                    faces[34].Corners3D[1] = new Vector3D(2.08 * width, 1.22 * height, 1 * depth);
                    faces[34].Corners3D[2] = new Vector3D(2 * width, 1.40 * height, 1 * depth);
                    faces[34].Corners3D[3] = new Vector3D(2 * width, 1.40 * height, 0 * depth);
                    faces[34].Center = new Vector3D(1.8 * width, 1.5 * height, depth / 2);

                    faces[35] = new Face();
                    faces[35].CubeSide = Face.Side.Left9;
                    faces[35].Corners3D = new Vector3D[4];
                    faces[35].Corners3D[0] = new Vector3D(1.92 * width, 1.10 * height, 0 * depth);
                    faces[35].Corners3D[1] = new Vector3D(1.92 * width, 1.10 * height, 1 * depth);
                    faces[35].Corners3D[2] = new Vector3D(1.80 * width, 1.35 * height, 1 * depth);
                    faces[35].Corners3D[3] = new Vector3D(1.80 * width, 1.35 * height, 0 * depth);
                    faces[35].Center = new Vector3D(2.5 * width, 0.8 * height, depth / 2);
                    // -------------------------------------------------------

                }
            }
            /*
            private void InitializeCube2()
            {
                faces = new Face[1];
                faces[0] = new Face();
                faces[0].Corners3D = new Vector3D[4];
                faces[0].Corners3D[0] = new Vector3D(0* width,0 * height, 0 * depth);
                faces[0].Corners3D[1] = new Vector3D(0 * width, 0 * height, 0 * depth);
                faces[0].Corners3D[2] = new Vector3D(0 * width, 0 * height, 0 * depth);
                faces[0].Corners3D[3] = new Vector3D(0 * width, 0 * height, 0 * depth);
                faces[0].Center = new Vector3D(0 * width, 0 * height, 0*depth);
            }
            */
            }
           
            //Calculates the 2D points of each face
            private void Update2DPoints(Point drawOrigin)
            {
                
                //Update the 2D points of all the faces
                for (int i = 0; i < faces.Length; i++)
                {
                    Update2DPoints(drawOrigin, i);
                }
            }

            private void Update2DPoints(Point drawOrigin, int faceIndex)
            {

                

                //Calculates the projected coordinates of the 3D points in a cube face
                PointF[] point2D = new PointF[4];
                float zoom = (float)Screen.PrimaryScreen.Bounds.Width / 1.5f;
                Point tmpOrigin = new Point(0, 0);

                //Convert 3D Points to 2D
                Math3D.Vector3D vec;
                for (int i = 0; i < point2D.Length; i++)
                {
                    vec = faces[faceIndex].Corners3D[i];
                    point2D[i] = Get2D(vec, drawOrigin);
                }

                //Update face
                faces[faceIndex].Corners2D = point2D;
            }

            //Rotating methods, has to translate the cube to the rotation point (center), rotate, and translate back
            
            private void RotateCubeX(float deltaX)
            {

               


                for (int i = 0; i < faces.Length; i++)
                {
                    //Apply rotation
                    //------Rotate points
                    Vector3D point0 = new Vector3D(0, 0, 0);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, cubeOrigin, point0); //Move corner to origin
                    faces[i].Corners3D = Math3D.RotateX(faces[i].Corners3D, deltaX);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, point0, cubeOrigin); //Move back

                    //-------Rotate center
                    faces[i].Center = Math3D.Translate(faces[i].Center, cubeOrigin, point0);
                    faces[i].Center = Math3D.RotateX(faces[i].Center, deltaX);
                    faces[i].Center = Math3D.Translate(faces[i].Center, point0, cubeOrigin);
                }
            }

            private void RotateCubeY(float deltaY)
            {

                

                for (int i = 0; i < faces.Length; i++)
                {
                    //Apply rotation
                    //------Rotate points
                    Vector3D point0 = new Vector3D(0, 0, 0);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, cubeOrigin, point0); //Move corner to origin
                    faces[i].Corners3D = Math3D.RotateY(faces[i].Corners3D, deltaY);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, point0, cubeOrigin); //Move back

                    //-------Rotate center
                    faces[i].Center = Math3D.Translate(faces[i].Center, cubeOrigin, point0);
                    faces[i].Center = Math3D.RotateY(faces[i].Center, deltaY);
                    faces[i].Center = Math3D.Translate(faces[i].Center, point0, cubeOrigin);
                }
            }

            private void RotateCubeZ(float deltaZ)
            {

              

                for (int i = 0; i < faces.Length; i++)
                {
                    //Apply rotation
                    //------Rotate points
                    Vector3D point0 = new Vector3D(0, 0, 0);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, cubeOrigin, point0); //Move corner to origin
                    faces[i].Corners3D = Math3D.RotateZ(faces[i].Corners3D, deltaZ);
                    faces[i].Corners3D = Math3D.Translate(faces[i].Corners3D, point0, cubeOrigin); //Move back

                    //-------Rotate center
                    faces[i].Center = Math3D.Translate(faces[i].Center, cubeOrigin, point0);
                    faces[i].Center = Math3D.RotateZ(faces[i].Center, deltaZ);
                    faces[i].Center = Math3D.Translate(faces[i].Center, point0, cubeOrigin);
                }
            }

            public Bitmap DrawCube(Point drawOrigin)
            {

               

                //Get the corresponding 2D
                Update2DPoints(drawOrigin);

                //Get the bounds of the final bitmap
                Rectangle bounds = getDrawingBounds();
                bounds.Width += drawOrigin.X;
                bounds.Height += drawOrigin.Y;

                Bitmap finalBmp = new Bitmap(bounds.Width, bounds.Height);
                Graphics g = Graphics.FromImage(finalBmp);

                g.SmoothingMode = SmoothingMode.AntiAlias;

                Array.Sort(faces);//sort faces from closets to farthest
                                  //message();


                if (drawWires)
                {
                    //------------ Color Rings -------------------
                    if (ring0)
                    {
                        
                        for (int i = faces.Length - 1; i >= 0; i--) //draw faces from back to front
                        {
                            GraphicsPath path1 = new GraphicsPath();
                            

                            path1.AddLine(faces[i].Corners2D[0], faces[i].Corners2D[1]);
                            path1.AddLine(faces[i].Corners2D[1], faces[i].Corners2D[2]);
                            path1.AddLine(faces[i].Corners2D[2], faces[i].Corners2D[3]);
                            path1.AddLine(faces[i].Corners2D[3], faces[i].Corners2D[0]);

                            PathGradientBrush pthGrBrush = new PathGradientBrush(path1);


                            pthGrBrush.CenterPoint = new PointF(200, 100);
                            pthGrBrush.CenterColor = Color.FromArgb(255, 139, 117, 0);


                            Color[] colors = { Color.FromArgb(255, 255, 215, 0) };
                            pthGrBrush.SurroundColors = colors;

                            g.FillPath(pthGrBrush, path1);


                            //---------------- Color Diamond ----------------

                            GraphicsPath path2 = new GraphicsPath();

                            path2.AddLine(faces[i].Corners2D[0], faces[i].Corners2D[1]);
                            path2.AddLine(faces[i].Corners2D[1], faces[i].Corners2D[2]);
                            path2.AddLine(faces[i].Corners2D[2], faces[i].Corners2D[3]);
                            path2.AddLine(faces[i].Corners2D[3], faces[i].Corners2D[0]);

                            PathGradientBrush pthGrBrush2 = new PathGradientBrush(path2);

                            pthGrBrush2.CenterColor = Color.FromArgb(255, 224, 255, 255);
                            Color[] colors2 = { Color.FromArgb(255, 135, 206, 250) };
                            pthGrBrush2.SurroundColors = colors2;


                            g.FillPolygon(pthGrBrush2, GetFrontFace10());
                            g.FillPolygon(pthGrBrush2, GetBackFace10());
                            g.FillPolygon(pthGrBrush2, GetLeftFace10());
                            g.FillPolygon(pthGrBrush2, GetRightFace10());
                            g.FillPolygon(pthGrBrush2, GetTopFace10());
                            g.FillPolygon(pthGrBrush2, GetBottomFace10());

                            g.FillPolygon(pthGrBrush2, GetFrontFace11());
                            g.FillPolygon(pthGrBrush2, GetBackFace11());
                            g.FillPolygon(pthGrBrush2, GetLeftFace11());
                            g.FillPolygon(pthGrBrush2, GetRightFace11());
                            g.FillPolygon(pthGrBrush2, GetTopFace11());
                            g.FillPolygon(pthGrBrush2, GetBottomFace11());

                        }
                    }
                    else if (ring1)
                    {
                        
                        for (int i = faces.Length - 1; i >= 0; i--) //draw faces from back to front
                        {

                            GraphicsPath path3 = new GraphicsPath();
                            path3.AddLine(faces[i].Corners2D[0], faces[i].Corners2D[1]);
                            path3.AddLine(faces[i].Corners2D[1], faces[i].Corners2D[2]);
                            path3.AddLine(faces[i].Corners2D[2], faces[i].Corners2D[3]);
                            path3.AddLine(faces[i].Corners2D[3], faces[i].Corners2D[0]);


                            PathGradientBrush pthGrBrush = new PathGradientBrush(path3);


                            pthGrBrush.CenterPoint = new PointF(200, 100);
                            pthGrBrush.CenterColor = Color.FromArgb(255, 255, 0, 0);


                            Color[] colors = { Color.FromArgb(255, 119, 136, 153) };
                            pthGrBrush.SurroundColors = colors;

                            g.FillPath(pthGrBrush, path3);


                        }
                    }

                }
               


                g.Dispose();

                return finalBmp;
            }

            //Converts 3D points to 2D points
            private PointF Get2D(Vector3D vec, Point drawOrigin)
            {

               
                PointF point2D = Get2D(vec);
                return new PointF(point2D.X + 150, point2D.Y + 150);
            }

            private PointF Get2D(Vector3D vec)
            {

                

                PointF returnPoint = new PointF();

                float zoom = (float)Screen.PrimaryScreen.Bounds.Width / 1.5f;
                Camera tempCam = new Camera();

                tempCam.position.x = cubeOrigin.x;
                tempCam.position.y = cubeOrigin.y;
                tempCam.position.z = (cubeOrigin.x * zoom) / cubeOrigin.x;

                float zValue = -vec.z - tempCam.position.z;

                returnPoint.X = (tempCam.position.x - vec.x) / zValue * zoom;
                returnPoint.Y = (tempCam.position.y - vec.y) / zValue * zoom;

                return returnPoint;
            }

            public PointF[] GetFrontFace()
            {

                return getFace(Face.Side.Front).Corners2D;
            }
            public PointF[] GetFrontFace2()
            {

                return getFace(Face.Side.Front2).Corners2D;
            }
            public PointF[] GetFrontFace3()
            {

                return getFace(Face.Side.Front3).Corners2D;
            }
            public PointF[] GetFrontFace4()
            {

                return getFace(Face.Side.Front4).Corners2D;
            }
            public PointF[] GetFrontFace5()
            {

                return getFace(Face.Side.Front5).Corners2D;
            }
            public PointF[] GetFrontFace6()
            {

                return getFace(Face.Side.Front6).Corners2D;
            }
            public PointF[] GetFrontFace7()
            {

                return getFace(Face.Side.Front7).Corners2D;
            }
            public PointF[] GetFrontFace8()
            {

                return getFace(Face.Side.Front8).Corners2D;
            }
            public PointF[] GetFrontFace9()
            {
                return getFace(Face.Side.Front9).Corners2D;
            }
            
            public PointF[] GetFrontFace10()
            {

                return getFace(Face.Side.Front10).Corners2D;
            }
            public PointF[] GetFrontFace11()
            {

                return getFace(Face.Side.Front11).Corners2D;
            }
           
            
            public PointF[] GetBackFace()
            {
                return getFace(Face.Side.Back).Corners2D;
            }
            public PointF[] GetBackFace2()
            {
                return getFace(Face.Side.Back2).Corners2D;
            }
            public PointF[] GetBackFace3()
            {
                return getFace(Face.Side.Back3).Corners2D;
            }
            public PointF[] GetBackFace4()
            {
                return getFace(Face.Side.Back4).Corners2D;
            }
            public PointF[] GetBackFace5()
            {
                return getFace(Face.Side.Back5).Corners2D;
            }
            public PointF[] GetBackFace6()
            {
                return getFace(Face.Side.Back6).Corners2D;
            }
            public PointF[] GetBackFace7()
            {
                return getFace(Face.Side.Back7).Corners2D;
            }
            public PointF[] GetBackFace8()
            {
                return getFace(Face.Side.Back8).Corners2D;
            }
            public PointF[] GetBackFace9()
            {
                return getFace(Face.Side.Back9).Corners2D;
            }
            public PointF[] GetBackFace10()
            {
                return getFace(Face.Side.Back10).Corners2D;
            }
            public PointF[] GetBackFace11()
            {
                return getFace(Face.Side.Back11).Corners2D;
            }
            
            public PointF[] GetRightFace()
            {
                return getFace(Face.Side.Right).Corners2D;
            }
            public PointF[] GetRightFace2()
            {
                return getFace(Face.Side.Right2).Corners2D;
            }
            public PointF[] GetRightFace3()
            {
                return getFace(Face.Side.Right3).Corners2D;
            }
            public PointF[] GetRightFace4()
            {
                return getFace(Face.Side.Right4).Corners2D;
            }
            public PointF[] GetRightFace5()
            {
                return getFace(Face.Side.Right5).Corners2D;
            }
            public PointF[] GetRightFace6()
            {
                return getFace(Face.Side.Right6).Corners2D;
            }
            public PointF[] GetRightFace7()
            {
                return getFace(Face.Side.Right7).Corners2D;
            }
            public PointF[] GetRightFace8()
            {
                return getFace(Face.Side.Right8).Corners2D;
            }
            public PointF[] GetRightFace9()
            {
                return getFace(Face.Side.Right9).Corners2D;
            }
            public PointF[] GetRightFace10()
            {
                return getFace(Face.Side.Right10).Corners2D;
            }
            public PointF[] GetRightFace11()
            {
                return getFace(Face.Side.Right11).Corners2D;
            }
            

            public PointF[] GetLeftFace()
            {
                return getFace(Face.Side.Left).Corners2D;
            }
            public PointF[] GetLeftFace2()
            {
                return getFace(Face.Side.Left2).Corners2D;
            }
            public PointF[] GetLeftFace3()
            {
                return getFace(Face.Side.Left3).Corners2D;
            }
            public PointF[] GetLeftFace4()
            {
                return getFace(Face.Side.Left4).Corners2D;
            }
            public PointF[] GetLeftFace5()
            {
                return getFace(Face.Side.Left5).Corners2D;
            }
            public PointF[] GetLeftFace6()
            {
                return getFace(Face.Side.Left6).Corners2D;
            }
            public PointF[] GetLeftFace7()
            {
                return getFace(Face.Side.Left7).Corners2D;
            }
            public PointF[] GetLeftFace8()
            {
                return getFace(Face.Side.Left8).Corners2D;
            }
            public PointF[] GetLeftFace9()
            {
                return getFace(Face.Side.Left9).Corners2D;
            }
            public PointF[] GetLeftFace10()
            {
                return getFace(Face.Side.Left10).Corners2D;
            }
            public PointF[] GetLeftFace11()
            {
                return getFace(Face.Side.Left11).Corners2D;
            }


            public PointF[] GetTopFace10()
            {
                return getFace(Face.Side.Top10).Corners2D;
            }

            public PointF[] GetTopFace11()
            {
                return getFace(Face.Side.Top11).Corners2D;
            }
            

            public PointF[] GetBottomFace10()
            {
                return getFace(Face.Side.Bottom10).Corners2D;
            }

            public PointF[] GetBottomFace11()
            {
                return getFace(Face.Side.Bottom11).Corners2D;
            }
            
            
            private Face getFace(Face.Side side)
            {
                //Find the correct side
                //Since faces are sorted in order of closest to farthest
                //They won't always be in the same index
                for (int i = 0; i < faces.Length; i++)
                {
                    if (faces[i].CubeSide == side)
                        return faces[i];
                }

                return null; //not found
            }
            

            private Rectangle getDrawingBounds()
            {
                //Find the farthest most points to calculate the size of the returning bitmap
                float left = float.MaxValue;
                float right = float.MinValue;
                float top = float.MaxValue;
                float bottom = float.MinValue;

                for (int i = 0; i < faces.Length; i++)
                {
                    for (int j = 0; j < faces[i].Corners2D.Length; j++)
                    {
                        if (faces[i].Corners2D[j].X < left)
                            left = faces[i].Corners2D[j].X;
                        if (faces[i].Corners2D[j].X > right)
                            right = faces[i].Corners2D[j].X;
                        if (faces[i].Corners2D[j].Y < top)
                            top = faces[i].Corners2D[j].Y;
                        if (faces[i].Corners2D[j].Y > bottom)
                            bottom = faces[i].Corners2D[j].Y;
                    }
                }

                return new Rectangle(0, 0, (int)Math.Round(right - left), (int)Math.Round(bottom - top));
            }
        }

        public static Vector3D RotateX(Vector3D point3D, float degrees)
        {
            //[ a  b  c ] [ x ]   [ x*a + y*b + z*c ]
            //[ d  e  f ] [ y ] = [ x*d + y*e + z*f ]
            //[ g  h  i ] [ z ]   [ x*g + y*h + z*i ]

            //[ 1    0        0   ]
            //[ 0   cos(x)  sin(x)]
            //[ 0   -sin(x) cos(x)]

            double cDegrees = degrees * PIOVER180;
            double cosDegrees = Math.Cos(cDegrees);
            double sinDegrees = Math.Sin(cDegrees);

            double y = (point3D.y * cosDegrees) + (point3D.z * sinDegrees);
            double z = (point3D.y * -sinDegrees) + (point3D.z * cosDegrees);

            return new Vector3D(point3D.x, y, z);
        }

        public static Vector3D RotateY(Vector3D point3D, float degrees)
        {
            //[ cos(x)   0    sin(x)]
            //[   0      1      0   ]
            //[-sin(x)   0    cos(x)]

            double cDegrees = degrees * PIOVER180;
            double cosDegrees = Math.Cos(cDegrees);
            double sinDegrees = Math.Sin(cDegrees);

            double x = (point3D.x * cosDegrees) + (point3D.z * sinDegrees);
            double z = (point3D.x * -sinDegrees) + (point3D.z * cosDegrees);

            return new Vector3D(x, point3D.y, z);
        }

        public static Vector3D RotateZ(Vector3D point3D, float degrees)
        {
            //[ cos(x)  sin(x) 0]
            //[ -sin(x) cos(x) 0]
            //[    0     0     1]

            double cDegrees = degrees * PIOVER180;
            double cosDegrees = Math.Cos(cDegrees);
            double sinDegrees = Math.Sin(cDegrees);

            double x = (point3D.x * cosDegrees) + (point3D.y * sinDegrees);
            double y = (point3D.x * -sinDegrees) + (point3D.y * cosDegrees);

            return new Vector3D(x, y, point3D.z);
        }

        public static Vector3D Translate(Vector3D points3D, Vector3D oldOrigin, Vector3D newOrigin)
        {
            Vector3D difference = new Vector3D(newOrigin.x - oldOrigin.x, newOrigin.y - oldOrigin.y, newOrigin.z - oldOrigin.z);
            points3D.x += difference.x;
            points3D.y += difference.y;
            points3D.z += difference.z;
            return points3D;
        }

        public static Vector3D[] RotateX(Vector3D[] points3D, float degrees)
        {
            for (int i = 0; i < points3D.Length; i++)
            {
                points3D[i] = RotateX((Vector3D)points3D[i], degrees);
            }
            return points3D;
        }

        public static Vector3D[] RotateY(Vector3D[] points3D, float degrees)
        {
            for (int i = 0; i < points3D.Length; i++)
            {
                points3D[i] = RotateY((Vector3D)points3D[i], degrees);
            }
            return points3D;
        }

        public static Vector3D[] RotateZ(Vector3D[] points3D, float degrees)
        {
            for (int i = 0; i < points3D.Length; i++)
            {
                points3D[i] = RotateZ((Vector3D)points3D[i], degrees);
            }
            return points3D;
        }

        public static Vector3D[] Translate(Vector3D[] points3D, Vector3D oldOrigin, Vector3D newOrigin)
        {
            for (int i = 0; i < points3D.Length; i++)
            {
                points3D[i] = Translate(points3D[i], oldOrigin, newOrigin);
            }
            return points3D;
        }
        


    }
}

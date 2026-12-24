using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
    public class DBlock
    {
        public bool depressed;

        public DBlock(bool _depressed){
	        depressed = _depressed;
        }

        public DBlock(){
	        depressed = false;
        }

    }
}

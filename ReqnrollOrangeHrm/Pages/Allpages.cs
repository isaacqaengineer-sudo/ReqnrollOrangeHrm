using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace ReqnrollOrangeHrm.Pages
{
    public static class Allpages
    {
        public static LoginFunctionality login { get; set;  }
       
        public static void initializeD(IPage page)
        {
            login = new LoginFunctionality(page);
        }   
    }
}

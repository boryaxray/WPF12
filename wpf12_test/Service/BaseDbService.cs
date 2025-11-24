using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using wpf12_test.Data;

namespace wpf12_test.Service
{
    public class BaseDbService
    {
        private BaseDbService()
        {
            context = new AppDbContext1();
        }
        private static BaseDbService? instance;
        public static BaseDbService Instance
        {
            get
            {
                if (instance == null)
                    instance = new BaseDbService();
                return instance;
            }
        }
        private AppDbContext1 context;
        public AppDbContext1 Context => context;
    }
}

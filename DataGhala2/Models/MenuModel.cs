<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.Data;

namespace DataGhala2.Models
{
    //a class which will hold the dynamic menus from the database after the stored procedure is executed
    public class MenuModel
    {
        public int Id;
        public int MenuOrder;
        public string MenuName;
        public string MenuIcon;
        public string PageUrl;
        public string MenuSelected;
        public List<SubMenuModel> SubMenus;

        public class SubMenuModel
        {
            public int SubMenuOrder;
            public string SubMenuName;
            public string PageUrl;
            public string SubMenuSelected;
        }

        //public class MenuHandler
        //{
        //    //public IList<MenuModel> GetMenu(int role_id, string pageAccessed)
        //    //{
        //    //    //var dbhandler = new DBHandler();
        //    //    string sql = "exec get_menu " + role_id + ", 'main', ''";

        //    //    DataTable menudata = dbhandler.GetAdhocData(sql);
        //    //    List<MenuModel> menulist = new List<MenuModel>();
        //    //    if (menudata.Rows.Count > 0)
        //    //    {
        //    //        for (int i = 0; i <= menudata.Rows.Count - 1; i++)
        //    //        {
        //    //            MenuModel menu = new MenuModel
        //    //            {
        //    //                MenuOrder = Convert.ToInt32(menudata.Rows[i]["MenuOrder"].ToString()),
        //    //                MenuName = menudata.Rows[i]["MainMenuName"].ToString(),
        //    //                MenuIcon = menudata.Rows[i]["MenuIcon"].ToString()
        //    //            };

        //    //            //check if menu has sub menus
        //    //            sql = "exec get_menu " + role_id + ", 'sub', '" + menudata.Rows[i]["MainMenuName"].ToString() + "'";

        //    //            DataTable submenudata = dbhandler.GetAdhocData(sql);
        //    //            List<SubMenuModel> submenulist = new List<SubMenuModel>();
        //    //            if (submenudata.Rows.Count > 0)
        //    //            {
        //    //                for (int j = 0; j <= submenudata.Rows.Count - 1; j++)
        //    //                {
        //    //                    SubMenuModel submenu = new SubMenuModel
        //    //                    {
        //    //                        SubMenuOrder = Convert.ToInt32(submenudata.Rows[j]["SubMenuOrder"].ToString()),
        //    //                        SubMenuName = submenudata.Rows[j]["SubMenuName"].ToString(),
        //    //                        PageUrl = submenudata.Rows[j]["PageUrl"].ToString()
        //    //                    };

        //    //                    //if sub menu is selected then also select main menu
        //    //                    if (pageAccessed == submenu.PageUrl.Replace("~", ""))
        //    //                    {
        //    //                        submenu.SubMenuSelected = "active";
        //    //                        menu.MenuSelected = "active";
        //    //                    }

        //    //                    submenulist.Add(submenu);
        //    //                }
        //    //                menu.PageUrl = "#";
        //    //                menu.SubMenus = submenulist;
        //    //            }
        //    //            else
        //    //            {
        //    //                menu.PageUrl = dbhandler.GetScalarItem("exec get_menu " + role_id + ", 'page_url', '" + menu.MenuName + "'");
        //    //                if (pageAccessed == menu.PageUrl.Replace("~", ""))
        //    //                    menu.MenuSelected = "active";
        //    //            }
        //    //            menulist.Add(menu);
        //    //        }
        //    //    }
        //    //    return menulist;
        //    //}
        //}
    }
}
=======
﻿//using System;
//using System.Collections.Generic;
//using System.Data;

//namespace DataGhala2.Models
//{
//    //a class which will hold the dynamic menus from the database after the stored procedure is executed
//    public class MenuModel
//    {
//        public int MenuOrder;
//        public string MenuName;
//        public string MenuIcon;
//        public string PageUrl;
//        public string MenuSelected;
//        public List<MenuModel> MenuList;

//        public class SubMenuModel
//        {
//            public int SubMenuOrder;
//            public string SubMenuName;
//            public string PageUrl;
//            public string SubMenuSelected;
//        }
//        public class MenuHandler
//        {
//            public IList<MenuModel> GetMenu(int role_id, string pageAccessed)
//            {
//                var dbhandler = new DBHandler();
//                string sql = "exec get_menu " + role_id + ", 'main', ''";

//                DataTable menudata = dbhandler.GetAdhocData(sql);
//                List<MenuModel> menulist = new List<MenuModel>();
//                if (menudata.Rows.Count > 0)
//                {
//                    for (int i = 0; i <= menudata.Rows.Count - 1; i++)
//                    {
//                        MenuModel menu = new MenuModel
//                        {
//                            MenuOrder = Convert.ToInt32(menudata.Rows[i]["MenuOrder"].ToString()),
//                            MenuName = menudata.Rows[i]["MainMenuName"].ToString(),
//                            MenuIcon = menudata.Rows[i]["MenuIcon"].ToString()
//                        };

//                        //check if menu has sub menus
//                        sql = "exec get_menu " + role_id + ", 'sub', '" + menudata.Rows[i]["MainMenuName"].ToString() + "'";

//                        DataTable submenudata = dbhandler.GetAdhocData(sql);
//                        List<SubMenuModel> submenulist = new List<SubMenuModel>();
//                        if (submenudata.Rows.Count > 0)
//                        {
//                            for (int j = 0; j <= submenudata.Rows.Count - 1; j++)
//                            {
//                                SubMenuModel subMenuModel = new SubMenuModel
//                                {
//                                    SubMenuOrder = Convert.ToInt32(submenudata.Rows[j]["SubMenuOrder"].ToString()),
//                                    SubMenuName = submenudata.Rows[j]["SubMenuName"].ToString(),
//                                    PageUrl = submenudata.Rows[j]["PageUrl"].ToString()
//                                };

//                                //if sub menu is selected then also select main menu
//                                if (pageAccessed == subMenuModel.PageUrl.Replace("~", ""))
//                                {
//                                    subMenuModel.SubMenuSelected = "active";
//                                    menu.MenuSelected = "active";
//                                }

//                                submenulist.Add(subMenuModel);
//                            }
//                            menu.PageUrl = "#";
//                            //menu.MenuList = submenulist;
//                        }
//                        else
//                        {
//                            menu.PageUrl = dbhandler.GetScalarItem("exec get_menu " + role_id + ", 'page_url', '" + menu.MenuName + "'");
//                            if (pageAccessed == menu.PageUrl.Replace("~", ""))
//                                menu.MenuSelected = "active";
//                        }
//                        menulist.Add(menu);
//                    }
//                }
//                return menulist;        //returns a list of menus with sub-menus
//            }
//        }
//    }
//}
>>>>>>> dataghalaproj2

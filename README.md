# 期末备考系统 ExamReviewSite

## 项目简介
本项目是基于本学期课程知识开发的 Web 端期末备考平台，围绕「资料阅读 + 在线刷题 + 错题巩固」核心场景，完整覆盖 HTML、JavaScript、C# 面向对象、ASP.NET WebForm、SQL 数据库五大课程模块。所有功能均使用课内所学技术实现，无超纲框架引入，既可作为期末课程作业，也可直接用于日常复习刷题。

## 技术栈
严格匹配本学期授课范围：
- **前端**：HTML5 语义化标签 + 原生 CSS 布局 + 原生 JavaScript（DOM 操作 + 事件）
- **后端**：ASP.NET WebForm（.aspx + .aspx.cs 后置代码），基于 .NET Framework 4.7.1
- **编程语言**：C# 基础语法 + 面向对象编程（封装、类、属性、方法）
- **数据库**：SQL Server + 原生 ADO.NET + 手写 SQL 语句（增删改查、多表联查、聚合分组）
- **核心考点落地**：ASP.NET 七大内置对象、页面生命周期、服务器控件、六大验证控件、状态管理（Session/Cookie/Application）

## 核心功能模块
### 1. 用户认证模块
- 用户注册：内置非空、密码一致性、手机号正则全套验证控件
- 用户登录：账号密码校验，支持「记住用户名 7 天」Cookie 持久化
- 登录状态管理：Session 保存用户信息，全页面权限校验
- 退出登录：销毁会话，跳转登录页

### 2. 复习资料阅读模块
- 按科目分类展示资料列表（HTML / JavaScript / C# / ASP.NET / SQL）
- 资料详情页查看完整内容，支持上一篇 / 下一篇快速切换
- 支持 URL 参数传递科目筛选条件

### 3. 在线刷题模块
- 支持按科目、题型（单选/判断）、题目数量自定义组卷
- 题目随机抽取，逐题作答，Session 保存答题进度
- 提交后自动判分、计算正确率，错题自动收录进错题本

### 4. 错题本模块
- 自动收录答错的题目，关联对应科目、题干、做错时间
- 支持标记「已掌握」、删除错题
- 多表联查展示错题详情

### 5. 全局统计模块
- Application 全局对象实现网站总访问量统计，带并发锁保证数据准确
- 首页科目概览，统计每个科目的资料数、题目数

## 实现原理与对应知识点
| 功能点 | 对应课程知识点 |
|--------|----------------|
| 登录状态判断、数据初始化 | Page.IsPostBack、页面生命周期、Page_Load 执行时机 |
| 记住用户名、会话保存 | Cookie 对象、Session 对象、Request/Response 对象 |
| 网站访问量统计 | Application 对象、Lock/UnLock 并发控制 |
| 注册表单校验 | RequiredFieldValidator、CompareValidator、RegularExpressionValidator、ValidationSummary 六大验证控件 |
| 列表数据展示 | Repeater、GridView 数据控件绑定 |
| 数据库交互 | ADO.NET 原生操作、参数化查询防 SQL 注入、DBHelper 封装类（面向对象封装思想） |
| 数据查询逻辑 | SQL 条件查询、模糊查询、内连接/左连接、聚合函数、分组统计、随机排序 |
| URL 参数传递 | Request.QueryString、Server.UrlEncode 编码 |

## 本地运行步骤
1. **环境要求**：Visual Studio 2013+、SQL Server（SQLEXPRESS 实例）、SSMS
2. **部署数据库**：在 SSMS 中执行建表脚本，生成 `ExamReviewDB` 数据库及 4 张业务表，插入初始测试数据
3. **配置连接**：修改项目根目录 `Web.config` 中数据库连接字符串，匹配本地 SQL Server 实例
4. **启动项目**：在 Visual Studio 中打开网站，将 `Login.aspx` 设为起始页，点击调试运行
5. **测试账号**：用户名 `admin`，密码 `123456`

## 开发过程中遇到的问题与解决方案
### 问题1：Web.config 配置报错「connectionStrings 对 web.config 无效」
- **现象**：添加数据库连接字符串后，生成时报配置节点无效
- **原因**：`connectionStrings` 不能作为根节点，必须嵌套在 `<configuration>` 内部
- **解决**：修正 Web.config 结构，所有配置项统一放在 `<configuration>` 根标签内，补充 `system.web` 等标准节点

### 问题2：大量 CS0103 报错「当前上下文中不存在名称 xxx」
- **现象**：所有页面后台代码引用控件时全部报错，无法编译
- **原因**：粘贴代码时遗漏控件 `runat="server"` 属性、页面顶部 `@Page` 指令不匹配，或控件未放在 `form runat="server"` 标签内
- **解决**：逐页核对 `@Page` 指令的类名与文件名，确保所有服务器控件带 `runat="server"` 且包裹在根 form 内，重新生成项目

### 问题3：复习资料列表页 404 无法找到资源
- **现象**：点击侧边栏科目链接，跳转 `ArticleList.aspx` 报 HTTP 404
- **原因**：创建页面时遗漏了资料列表、资料详情两个页面，网站根目录不存在对应文件
- **解决**：在项目中新建 `ArticleList.aspx`、`ArticleDetail.aspx` 两个 Web 窗体，粘贴对应前后端代码

### 问题4：SqlParameter 集合冲突异常
- **现象**：点击资料详情页「下一篇」、答题页「下一题」时，报错「另一个 SqlParameterCollection 中已包含 SqlParameter」
- **原因**：同一个 `SqlParameter` 对象被重复添加到多个 `SqlCommand` 中，参数对象归属冲突
- **解决**：重构 `DBHelper` 类，放弃 `AddRange` 直接添加原对象，改为遍历参数后创建新的 `SqlParameter` 副本，每个命令使用独立参数对象，彻底解决复用冲突

### 问题5：C# 科目列表空白，标题只显示「C」
- **现象**：点击 C# 科目跳转后，页面标题显示为「C复习资料」，列表无数据
- **原因**：`#` 是 URL 特殊字符，会被浏览器识别为锚点截断，服务器实际只收到参数 `C`，无法匹配数据库中 `C#` 的科目
- **解决**：所有跳转链接使用 `Server.UrlEncode()` 对科目名称进行 URL 编码，`#` 编码为 `%23`，确保参数完整传递到服务器

## 项目总结
本项目 100% 基于本学期课程知识实现，将课本中分散的知识点落地为完整的可运行系统，覆盖了 WebForm 核心考点、SQL 数据库操作、前端基础交互、面向对象封装思想。项目结构清晰，模块独立，可在此基础上继续扩充题库、资料内容，满足期末复习的实际使用需求。

-- ============================================================
-- MiniMES 数据库完整建库脚本
-- 执行方式：SSMS 新建查询 → 全选粘贴 → F5 执行
-- ============================================================

-- ────────────────────────────────────────────────────────────
-- 第一步：创建数据库
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'MiniMES')
BEGIN
    CREATE DATABASE MiniMES;
    PRINT '数据库 MiniMES 创建成功';
END
ELSE
    PRINT '数据库 MiniMES 已存在，跳过创建';
GO

USE MiniMES;
GO

-- ────────────────────────────────────────────────────────────
-- 第二步：建表（按外键依赖顺序，先建被引用的表）
-- ────────────────────────────────────────────────────────────

-- 【1】物料表
IF OBJECT_ID('tb_material', 'U') IS NOT NULL DROP TABLE tb_material;
CREATE TABLE tb_material (
    id          INT           IDENTITY(1,1) PRIMARY KEY,
    mat_code    NVARCHAR(50)  NOT NULL UNIQUE,       -- 物料编码（唯一）
    mat_name    NVARCHAR(100) NOT NULL,              -- 物料名称
    spec        NVARCHAR(200) NULL,                  -- 规格型号
    unit        NVARCHAR(20)  NULL,                  -- 单位
    create_time DATETIME      NOT NULL DEFAULT GETDATE(),
    create_by   NVARCHAR(50)  NULL,
    is_deleted  INT           NOT NULL DEFAULT 0     -- 0正常 1已删除
);
PRINT '表 tb_material 创建成功';
GO

-- 【2】工序表
IF OBJECT_ID('tb_process', 'U') IS NOT NULL DROP TABLE tb_process;
CREATE TABLE tb_process (
    id          INT            IDENTITY(1,1) PRIMARY KEY,
    proc_code   NVARCHAR(50)   NOT NULL UNIQUE,      -- 工序编码（唯一）
    proc_name   NVARCHAR(100)  NOT NULL,             -- 工序名称
    std_time    DECIMAL(10,2)  NULL,                 -- 标准工时（分钟）
    create_time DATETIME       NOT NULL DEFAULT GETDATE(),
    create_by   NVARCHAR(50)   NULL,
    is_deleted  INT            NOT NULL DEFAULT 0
);
PRINT '表 tb_process 创建成功';
GO

-- 【3】设备表
IF OBJECT_ID('tb_equipment', 'U') IS NOT NULL DROP TABLE tb_equipment;
CREATE TABLE tb_equipment (
    id          INT           IDENTITY(1,1) PRIMARY KEY,
    eq_code     NVARCHAR(50)  NOT NULL UNIQUE,       -- 设备编码（唯一）
    eq_name     NVARCHAR(100) NOT NULL,              -- 设备名称
    line_name   NVARCHAR(100) NULL,                  -- 所在产线
    status      INT           NOT NULL DEFAULT 1,    -- 1正常 2维修中 3停用
    create_time DATETIME      NOT NULL DEFAULT GETDATE(),
    create_by   NVARCHAR(50)  NULL,
    is_deleted  INT           NOT NULL DEFAULT 0
);
PRINT '表 tb_equipment 创建成功';
GO

-- 【4】不良类型表（tb_defect_record 会引用它，所以先建）
IF OBJECT_ID('tb_defect_type', 'U') IS NOT NULL DROP TABLE tb_defect_type;
CREATE TABLE tb_defect_type (
    id          INT           IDENTITY(1,1) PRIMARY KEY,
    code        NVARCHAR(50)  NULL,                  -- 不良代码
    name        NVARCHAR(100) NOT NULL,              -- 不良名称
    create_time DATETIME      NOT NULL DEFAULT GETDATE(),
    is_deleted  INT           NOT NULL DEFAULT 0
);
PRINT '表 tb_defect_type 创建成功';
GO

-- 【5】生产工单表（外键 → tb_material）
IF OBJECT_ID('tb_work_order', 'U') IS NOT NULL DROP TABLE tb_work_order;
CREATE TABLE tb_work_order (
    id           INT           IDENTITY(1,1) PRIMARY KEY,
    wo_no        NVARCHAR(50)  NOT NULL UNIQUE,      -- 工单号（唯一，格式 WO+日期+流水）
    mat_id       INT           NULL,                 -- 关联物料 FK
    plan_qty     INT           NOT NULL DEFAULT 0,   -- 计划数量
    complete_qty INT           NOT NULL DEFAULT 0,   -- 完工数量
    status       INT           NOT NULL DEFAULT 0,
    -- 状态：0待下达 1已下达 2生产中 3已完成 4关闭
    plan_start   DATETIME      NULL,                 -- 计划开始时间
    plan_end     DATETIME      NULL,                 -- 计划完成时间
    actual_start DATETIME      NULL,                 -- 实际开始时间
    actual_end   DATETIME      NULL,                 -- 实际完成时间
    remark       NVARCHAR(500) NULL,                 -- 备注
    create_time  DATETIME      NOT NULL DEFAULT GETDATE(),
    create_by    NVARCHAR(50)  NULL,
    is_deleted   INT           NOT NULL DEFAULT 0,
    CONSTRAINT FK_wo_material FOREIGN KEY (mat_id)
        REFERENCES tb_material(id)
);
PRINT '表 tb_work_order 创建成功';
GO

-- 【6】工单工序明细表（外键 → tb_work_order + tb_process）
IF OBJECT_ID('tb_wo_process', 'U') IS NOT NULL DROP TABLE tb_wo_process;
CREATE TABLE tb_wo_process (
    id         INT  IDENTITY(1,1) PRIMARY KEY,
    wo_id      INT  NOT NULL,                        -- 关联工单 FK
    proc_id    INT  NOT NULL,                        -- 关联工序 FK
    seq_no     INT  NOT NULL DEFAULT 0,              -- 工序执行顺序
    plan_qty   INT  NOT NULL DEFAULT 0,              -- 计划数量
    done_qty   INT  NOT NULL DEFAULT 0,              -- 完工数量
    defect_qty INT  NOT NULL DEFAULT 0,              -- 不良数量
    status     INT  NOT NULL DEFAULT 0,              -- 0未开始 1进行中 2已完成
    CONSTRAINT FK_wop_workorder FOREIGN KEY (wo_id)
        REFERENCES tb_work_order(id),
    CONSTRAINT FK_wop_process FOREIGN KEY (proc_id)
        REFERENCES tb_process(id)
);
PRINT '表 tb_wo_process 创建成功';
GO

-- 【7】过站报工记录表（外键 → tb_work_order + tb_process + tb_equipment）
IF OBJECT_ID('tb_report_record', 'U') IS NOT NULL DROP TABLE tb_report_record;
CREATE TABLE tb_report_record (
    id          INT           IDENTITY(1,1) PRIMARY KEY,
    wo_id       INT           NOT NULL,              -- 关联工单 FK
    proc_id     INT           NOT NULL,              -- 关联工序 FK
    eq_id       INT           NULL,                  -- 关联设备 FK（可空）
    done_qty    INT           NOT NULL DEFAULT 0,    -- 完工数量
    defect_qty  INT           NOT NULL DEFAULT 0,    -- 不良数量
    good_qty    AS (done_qty - defect_qty) PERSISTED,-- 计算列：良品数（自动计算，持久化存储）
    operator    NVARCHAR(50)  NULL,                  -- 操作人
    report_time DATETIME      NOT NULL DEFAULT GETDATE(),
    remark      NVARCHAR(500) NULL,
    CONSTRAINT FK_rr_workorder  FOREIGN KEY (wo_id)
        REFERENCES tb_work_order(id),
    CONSTRAINT FK_rr_process    FOREIGN KEY (proc_id)
        REFERENCES tb_process(id),
    CONSTRAINT FK_rr_equipment  FOREIGN KEY (eq_id)
        REFERENCES tb_equipment(id)
);
PRINT '表 tb_report_record 创建成功';
GO

-- 【8】不良记录表（外键 → tb_work_order + tb_defect_type）
IF OBJECT_ID('tb_defect_record', 'U') IS NOT NULL DROP TABLE tb_defect_record;
CREATE TABLE tb_defect_record (
    id             INT           IDENTITY(1,1) PRIMARY KEY,
    wo_id          INT           NOT NULL,           -- 关联工单 FK
    proc_id        INT           NOT NULL,           -- 关联工序（不做FK，允许灵活）
    defect_type_id INT           NULL,               -- 关联不良类型 FK
    defect_qty     INT           NOT NULL DEFAULT 0, -- 不良数量
    handler        NVARCHAR(50)  NULL,               -- 处理人
    handle_result  NVARCHAR(500) NULL,               -- 处理结果
    record_time    DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_dr_workorder   FOREIGN KEY (wo_id)
        REFERENCES tb_work_order(id),
    CONSTRAINT FK_dr_defecttype  FOREIGN KEY (defect_type_id)
        REFERENCES tb_defect_type(id)
);
PRINT '表 tb_defect_record 创建成功';
GO

-- 【9】操作日志表（无外键）
IF OBJECT_ID('tb_operation_log', 'U') IS NOT NULL DROP TABLE tb_operation_log;
CREATE TABLE tb_operation_log (
    id       INT           IDENTITY(1,1) PRIMARY KEY,
    module   NVARCHAR(50)  NULL,                     -- 模块名（如：物料管理）
    action   NVARCHAR(50)  NULL,                     -- 操作类型（如：新增、删除）
    content  NVARCHAR(500) NULL,                     -- 操作内容描述
    operator NVARCHAR(50)  NULL,                     -- 操作人
    op_time  DATETIME      NOT NULL DEFAULT GETDATE(),
    ip       NVARCHAR(50)  NULL                      -- 操作IP（备用）
);
PRINT '表 tb_operation_log 创建成功';
GO

-- ────────────────────────────────────────────────────────────
-- 第三步：插入测试数据
-- ────────────────────────────────────────────────────────────

-- 测试物料（3条）
INSERT INTO tb_material (mat_code, mat_name, spec, unit, create_by)
VALUES
    ('M001', '主控板',  'V1.0',  'PCS', 'admin'),
    ('M002', '外壳',    '黑色',  'PCS', 'admin'),
    ('M003', '连接器',  'USB-C', '个',  'admin');
PRINT '测试物料插入成功';
GO

-- 测试工序（4条）
INSERT INTO tb_process (proc_code, proc_name, std_time, create_by)
VALUES
    ('P001', 'SMT贴片',  30.00, 'admin'),
    ('P002', '插件焊接', 20.00, 'admin'),
    ('P003', '功能测试', 15.00, 'admin'),
    ('P004', '外观检查', 10.00, 'admin');
PRINT '测试工序插入成功';
GO

-- 测试设备（3条）
INSERT INTO tb_equipment (eq_code, eq_name, line_name, create_by)
VALUES
    ('EQ001', '贴片机1号',  'A线', 'admin'),
    ('EQ002', '回流焊1号',  'A线', 'admin'),
    ('EQ003', '测试台1号',  'B线', 'admin');
PRINT '测试设备插入成功';
GO

-- 不良类型（4条）
INSERT INTO tb_defect_type (code, name)
VALUES
    ('D001', '尺寸超差'),
    ('D002', '外观不良'),
    ('D003', '功能失效'),
    ('D004', '焊接不良');
PRINT '不良类型插入成功';
GO

-- ────────────────────────────────────────────────────────────
-- 第四步：创建工单号生成存储过程
-- ────────────────────────────────────────────────────────────

IF OBJECT_ID('sp_gen_wo_no', 'P') IS NOT NULL
    DROP PROCEDURE sp_gen_wo_no;
GO

CREATE PROCEDURE sp_gen_wo_no
    @wo_no NVARCHAR(50) OUTPUT   -- 输出参数：返回生成的工单号
AS
BEGIN
    SET NOCOUNT ON;

    -- 取今天日期，格式 yyyyMMdd
    DECLARE @date NVARCHAR(8) = CONVERT(NVARCHAR(8), GETDATE(), 112);

    -- 统计今天已存在的工单数量（含已删除，避免流水号重复）
    DECLARE @cnt INT;
    SELECT @cnt = COUNT(*)
    FROM tb_work_order
    WHERE wo_no LIKE 'WO' + @date + '%';

    -- 拼接工单号：WO + 日期 + 4位流水（不足4位前面补0）
    -- 例：WO202503170001
    SET @wo_no = 'WO' + @date + RIGHT('0000' + CAST(@cnt + 1 AS VARCHAR(4)), 4);
END;
GO

PRINT '存储过程 sp_gen_wo_no 创建成功';

-- ────────────────────────────────────────────────────────────
-- 验证：查看所有建好的表
-- ────────────────────────────────────────────────────────────
SELECT
    name        AS 表名,
    create_date AS 创建时间
FROM sys.tables
WHERE type = 'U'
ORDER BY create_date;
GO

PRINT '========== 全部执行完成 ==========';
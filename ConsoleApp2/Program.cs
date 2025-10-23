using System.Drawing;
using QuestPDF.Drawing;
using QuestPDF.Previewer;

namespace ConsoleApp2;

using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

// 테스트
class Program
{
    static void Main(string[] args)
    {
        var baseDir = AppContext.BaseDirectory;

        var fontPath = Path.Combine(baseDir, "NanumGothic-Regular.ttf");
        if (!File.Exists(fontPath))
        {
            Console.WriteLine($"폰트 없음: {fontPath}");
            return;
        }

        FontManager.RegisterFont(File.OpenRead(fontPath));

        var korean = TextStyle.Default.FontFamily("NanumGothic");


        Document.Create(c =>
            {
                c.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(36);
                    p.DefaultTextStyle(korean);
                    p.Header().Element(BuildHeader);
                    p.Content().Element(BuildBody);
                    p.Footer().Element(FooterBrand);
                });

                c.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(36);
                    p.DefaultTextStyle(korean);
                    p.Header().Element(JobHeader);
                    p.Content().Element(JobBody);
                    p.Footer().Element(FooterBrand);
                });
            })
            //.ShowInPreviewer(); // 프리뷰 창을 띄움(도구가 설치되어 있어야 함)
        .GeneratePdf("test.pdf");
    }

    static void JobHeader(IContainer container) =>
        container.Column(col =>
        {
            // 상단: 상단: 좌측 제목(밑줄) + 우측 결재표
            col.Item().Element(JobTopTitleAndApproval);

            // 2) 하단: 메타정보 2행 테이블
            //col.Item().PaddingTop(8).Element(MetaTable);
        });
    static void JobTopTitleAndApproval(IContainer container)
        => container.Row(r =>
        {
            //r.Spacing(12); // 제목과 결재표 사이 간격

            // 좌측: 큰 제목 + 밑줄
            r.RelativeItem()
                .PaddingTop(12)
                .Column(cc =>
                {
                    cc.Spacing(1);

                    cc.Item().AlignCenter().Text("주요 작업 및 업무개선 실적")
                        .Bold().FontSize(17);
                    cc.Item()
                        .PaddingTop(1)
                        .PaddingLeft(160)
                        .PaddingRight(160)
                        .LineHorizontal(1.1f)
                        .LineColor(Colors.Black);
                });
        });

    record WorksItems(string Date, string Place, string BeforeImagePath, string AfterImagePath, string Remark);
    
    static void JobBody(IContainer container) =>
        container.Column(col =>
        {
           

            var items = new List<WorksItems>
            {
                new("2019.06.01", "남/여 탈의실", "W:\\ImageServer\\Trash\\2025\\10\\17\\20251017/20251017010359587_e79ae5c8_scaled_1000000020.webp", "W:\\ImageServer\\UserFolder/20250915014143309_ddfb335b_test.jpg", "남/여 탈의실 정돈 및 바닥 먼지제거"),
                new("2019.06.03", "사무실 2층", "before2.jpg", "after2.jpg", "왁스작업 완료, 바닥광택 양호")
                /* 데이터 추가는 여기에 */
            };

            // 제목
            col.Item().PaddingTop(10).DefaultTextStyle(TextStyle.Default.SemiBold()).Text("■ 주요 작업실적").FontSize(15)
                .FontColor(Colors.Black);
           
            // 아이템 반복
            for (int i = 0; i < items.Count; i++)
            {
                var idx = i + 1;
                col.Item().PaddingTop(6).Element(c => BuildWorkCard(c, items[i], idx));

            }
        });

    static void BuildWorkCard(IContainer container, WorksItems item, int index)
    {
        container.Decoration(dec =>
        {
            dec.Before().LineHorizontal(0.7f).LineColor(Colors.Black);
            
            dec.Content().Table(t =>
            {
                t.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(26); // 번호 칸
                    c.RelativeColumn(); // 좌측(전)
                    c.RelativeColumn(); // 우측(후)
                });
                ;
                // 공용 스타일
                IContainer Grid(IContainer x) => x.Border(1).BorderColor(Colors.Grey.Lighten2);
                
                IContainer HeaderCell(IContainer x) => Grid(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                IContainer LabelCell(IContainer x) => Grid(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                IContainer ValueCell(IContainer x) => Grid(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                IContainer NumberingCell(IContainer x) => x
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                IContainer RemarkHeaderCell(IContainer x) => Grid(x)
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                IContainer RemarkCell(IContainer x) => Grid(x)
                    .PaddingVertical(6).PaddingHorizontal(8)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10).LineHeight(1.8f))
                    .AlignLeft();
                
                
                // 1행 : 일자 / 장소 (번호칸은 비움)
                t.Cell(); // 번호칸 빈셀
                t.Cell().ColumnSpan(2).Table(inner =>
                {
                    inner.ColumnsDefinition(cc =>
                    {
                        cc.ConstantColumn(50); // 일자
                        cc.RelativeColumn(); // 날짜 값
                        cc.ConstantColumn(50); // 장소
                        cc.RelativeColumn(); // 장소 값
                    });
                    
                    inner.Cell().Element(LabelCell).Text("일자");
                    inner.Cell().Element(ValueCell).Text(item.Date);

                    inner.Cell().Element(LabelCell).Text("장소");
                    inner.Cell().Element(ValueCell).Text(item.Place);
                    
                });

                // 2행 : 작업 전 / 작업 후 라벨
                t.Cell(); // 번호칸 비움
                t.Cell().Element(HeaderCell).Text("작업 전");
                t.Cell().Element(HeaderCell).Text("작업 후");
                
                // 3행 : 번호 + 이미지 2 장
                t.Cell().Element(NumberingCell).Text(index.ToString());

                void ImageCell(IContainer x, string path)
                {
                    var full = Path.Combine(AppContext.BaseDirectory, path);
                    if (!File.Exists(full))
                    {
                        x.Element(v => Grid(v).Height(160)
                            .AlignCenter().AlignMiddle()
                            .Text("이미지 없음").FontSize(10).FontColor(Colors.Grey.Darken1));
                        return;
                    }

                    var bytes = File.ReadAllBytes(full);
                    x.Element(v => Grid(v).Padding(10).Height(160)
                        .Image(bytes, ImageScaling.FitArea));   // 비율 유지하여 영역에 맞춤
                }
                
                t.Cell().Element(c => ImageCell(c, item.BeforeImagePath));
                t.Cell().Element(c => ImageCell(c, item.AfterImagePath));
                
                // -- 4행 : 비고 (좌측 라벨 + 우측 값 2열 병합)
                t.Cell(); // 번호칸 비움
                t.Cell().ColumnSpan(2).Table(inner =>
                {
                    inner.ColumnsDefinition(cc =>
                    {
                        cc.ConstantColumn(50);  // "비고"
                        cc.RelativeColumn();    // 내용
                    });

                    inner.Cell().Element(RemarkHeaderCell).Text("비고");
                    inner.Cell().Element(RemarkCell)
                        .Text(item.Remark);

                });

            });
            dec.After().LineHorizontal(0.7f).LineColor(Colors.Grey.Darken2);
        });
    }
    
    
    #region  첫장

    

    #region Footer 부분
    static void FooterBrand(IContainer container)
    {
        var baseDir = AppContext.BaseDirectory;
        var logoPath = Path.Combine(baseDir, "logo.png");
        if (!File.Exists(logoPath)) return;

        var imageBytes = File.ReadAllBytes(logoPath);

        container.Height(24).PaddingTop(2).Decoration(dec =>
        {
            dec.Content().Row(r =>
            {
                r.RelativeItem();                          // ← 왼쪽 여백(스페이서)
                r.ConstantItem(100)                         // 로고 박스 폭(조절)
                    .AlignRight()
                    .Image(imageBytes, ImageScaling.FitHeight);      // 높이에 맞춰 비율 유지
            });
        });
    }
    #endregion

    
    #region 헤더부분

    // 헤더 //
    static void BuildHeader(IContainer container) =>
        container.Column(col =>
        {
            // 상단: 상단: 좌측 제목(밑줄) + 우측 결재표
            col.Item().Element(TopTitleAndApproval);

            // 2) 하단: 메타정보 2행 테이블
            //col.Item().PaddingTop(8).Element(MetaTable);
        });

    // (1) 좌측 제목 + 우측 결재표
    static void TopTitleAndApproval(IContainer container)
        => container.Row(r =>
        {
            //r.Spacing(12); // 제목과 결재표 사이 간격

            // 좌측: 큰 제목 + 밑줄
            r.RelativeItem()
                .PaddingTop(12)
                .Column(cc =>
                {
                    cc.Spacing(1);

                    cc.Item().AlignCenter().Text("( 6 )월 주요 업무실적 및 계획")
                        .Bold().FontSize(25);
                    cc.Item()
                        .PaddingTop(1)
                        .PaddingLeft(20)
                        .PaddingRight(20)
                        .LineHorizontal(1.5f)
                        .LineColor(Colors.Black);
                    cc.Item().PaddingTop(8).Element(MetaTable);
                });

            // 우측: 결재표 (폭은 상황에 맞게 조절)
            r.ConstantItem(150)
                //.PaddingLeft(6) // 추가 여백
                .Element(ApprovalTable);
        });

    // (1-a) 결재표
    static void ApprovalTable(IContainer container)
        => container.Table(t =>
        {
            // 열: [좌 라벨(결/재) | 소장 | 지사장]
            t.ColumnsDefinition(c =>
            {
                c.ConstantColumn(26); // '결/재' 열
                c.RelativeColumn(); // 소장
                c.RelativeColumn(); // 지사장
            });

            // 공통 셀 스타일 헬퍼
            IContainer Cell(IContainer c) => c
                .Border(1).BorderColor(Colors.Grey.Darken2)
                .PaddingVertical(6).PaddingHorizontal(6)
                .AlignCenter().AlignMiddle();

            // 1행:  [결] [소장] [지사장] (소장/지사장 헤더)
            t.Cell().RowSpan(3) // ← 세 행 병합
                .Element(Cell)
                .Text("결\n\n\n재"); // 두 줄로 표기


            t.Cell().Element(Cell).Text("소  장");
            t.Cell().Element(Cell).Text("지사장");

            t.Cell().Element(Cell).Text("\n\n");
            t.Cell().Element(Cell).Text("\n\n");

            // 3행: 
            t.Cell().Element(Cell).Text("/");
            t.Cell().Element(Cell).Text("/");
        });

    // (2) 메타정보 2행 테이블
    static void MetaTable(IContainer container)
    {
        container.Decoration(dec =>
        {
            dec.Before().LineHorizontal(0.7f).LineColor(Colors.Black);

            dec.Content().Table(t =>
            {
                // 열: [라벨|값|라벨|값] 패턴
                t.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(70); // 라벨1
                    c.RelativeColumn(); // 값1
                    c.ConstantColumn(70); // 라벨2
                    c.RelativeColumn(); // 값2
                });

                IContainer LabelCell(IContainer c) => c
                    .Background(Colors.Grey.Lighten3)
                    .Border(1).BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(6).PaddingHorizontal(6)
                    .AlignCenter()
                    .AlignMiddle();

                IContainer ValueCell(IContainer c) => c
                    .Border(1).BorderColor(Colors.Grey.Lighten2)
                    .PaddingVertical(6)
                    .PaddingHorizontal(2)
                    .AlignCenter()
                    .AlignMiddle();

                // 1행
                t.Cell().Element(LabelCell).Text("작성일자");
                t.Cell().Element(ValueCell).Text("2019. 06. 28일 (금)"); // 값1
                t.Cell().Element(LabelCell).Text("본부/지사");
                t.Cell().Element(ValueCell).Text("미화전략TF"); // 값 2

                // 2행
                t.Cell().Element(LabelCell).Text("사업장명");
                t.Cell().Element(ValueCell).Text("신화테마파크"); // 값 3
                t.Cell().Element(LabelCell).Text("작성자");
                t.Cell().Element(ValueCell).Text("이정제"); // 값 4
            });

            dec.After().LineHorizontal(0.7f).LineColor(Colors.Black);
        });
    }
    #endregion

    #region 바디부분

    // 바디
    static void BuildBody(IContainer container) =>
        container.Column(col =>
        {
            #region 당월 주요 업무 Body [1]
            col.Item().PaddingTop(10).DefaultTextStyle(TextStyle.Default.SemiBold()).Text("1. 당월 주요 업무").FontSize(12).FontColor(Colors.Black); // 고정
            col.Item().PaddingTop(6).Element(MonthlyWorkTable);
            #endregion

            #region 자체 품질평가 결과 Body [2]
            col.Item().PaddingTop(10)  // 섹션 위 여백
                .DefaultTextStyle(TextStyle.Default.SemiBold())
                .Text("2. 자체 품질평가 결과")
                .FontSize(12).FontColor(Colors.Black);

            // [단위 : %]는 표와 함께 렌더링: 표 바로 위(Before)에 우측 정렬로 배치
            col.Item().Element(cont =>
            {
                cont.Decoration(dec =>
                {
                    // 표 바로 위 줄에 [단위 : %]를 우측에 그리기 (간격 아주 작게)
                    dec.Before().AlignRight()
                        .PaddingBottom(2)                 // 표와의 간격 (0~2로 조절)
                        .Text(t => t.Span("[단위 : %]").FontSize(8));

                    // 표 본문
                    dec.Content().Element(SelfQeTable);
                });
            });
            #endregion

            #region 차월 계획
            col.Item().PaddingTop(10)  // 섹션 위 여백
                .DefaultTextStyle(TextStyle.Default.SemiBold())
                .Text("3. 차월 계획")
                .FontSize(12).FontColor(Colors.Black);
            
            col.Item().PaddingTop(6).Element(NextMonthlyWorkTable);
            #endregion
        });

    
    
 
    
    // 표 그리기 1
    static void MonthlyWorkTable(IContainer container)
    {
        // 정기업무 샘플 데이터 [계획 부분]
        var regularPlan = new[]
        {
            "사무실 1,2층 바닥 왁스작업",
            "샤워장 세정작업",
            "남·여 탈의실 청소"
        };
        
        // 정기업무 샘플 데이터 [결과/실적 부분]
        var regularResult = new[]
        {
            "사무실 1층 바닥 왁스작업 완료(2층 차월 예정)",
            "고압세척기 및 전용세제 사용으로 작업완료",
            "남·여 탈의실 정리정돈 및 바닥 먼지제거 완료"
        };
        
        // 교육 샘플 데이터 [계획 부분]
        var eduPlan = new[]
        {
            "산업안전보건교육",
            "장비교육",
            "신규입사자 교육"
        };
        
        // 교육 샘플 데이터 [결과/실적 부분]
        var eduResult = new[]
        {
            "넘어짐 재해예방의 관한 사항 교육",
            "I-MOP 및 T12 사용방법 교육",
            "채용시 교육 및 MSDS 교육 실시"
        };
        
        // 기타 샘플 데이터 [계획 부분]
        var etcPlan = new[]
        {
            "계약선 산업안전보건 점검"
        };

        // 기타 샘플 데이터 [결과/실적 부분]
        var etcResult = new[]
        {
            "서류 점검 및 창고 점검 양호"
        };
        
        container.Decoration(dec =>
        {
            // 표 맨위 선
            dec.Before()
                .LineHorizontal(0.7f)
                .LineColor(Colors.Black);
            
            // 본문
            dec.Content().Table(t =>
            {
                // 컬럼 정의
                t.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(90); // 구분
                    c.RelativeColumn(1.1f); // 계획
                    c.RelativeColumn(1.1f); // 결과/실적
                });
                
                // 공통 셀 스타일
                IContainer Cell(IContainer x) => x
                    .Border(1).BorderColor(Colors.Grey.Lighten2);
                    
                // 헤더 셀
                IContainer HeaderCell(IContainer x) => Cell(x)
                    .Background(Colors.Grey.Lighten3) // 헤더 셀 배경색상
                    .PaddingVertical(8).PaddingHorizontal(8)
                    //.DefaultTextStyle(TextStyle.Default.SemiBold()) // 약간 굵게
                    .DefaultTextStyle(TextStyle.Default.FontSize(11))
                    .AlignCenter()
                    .AlignMiddle(); // 중앙 정렬

                // 구분 셀
                IContainer CatCell(IContainer x) => Cell(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(8).PaddingHorizontal(8)
                    //.DefaultTextStyle(TextStyle.Default.SemiBold())
                    .DefaultTextStyle(TextStyle.Default.FontSize(11))
                    .AlignCenter()
                    .AlignMiddle(); // 중앙 정렬
                
                // 일반 셀
                IContainer BodyCell(IContainer x) => Cell(x)
                    .PaddingVertical(4).PaddingHorizontal(5)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10).LineHeight(1.7f));
                
                // 헤더
                t.Header(h =>
                {
                    h.Cell().Element(HeaderCell).Text("구분");
                    h.Cell().Element(HeaderCell).Text("계획");
                    h.Cell().Element(HeaderCell).Text("결과/실적");
                });
                
                // 정기업무 행
                t.Cell().Element(CatCell).Text("정기 업무");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < regularPlan.Length; i++)
                    {
                        txt.Line($"{i + 1}. {regularPlan.ElementAtOrDefault(i) ?? ""}");
                    }
                });
                
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < regularResult.Length; i++)
                    {
                        txt.Line($"{i + 1}. {regularResult.ElementAtOrDefault(i) ?? ""}");
                    }
                });
                
                // 교육 행
                t.Cell().Element(CatCell).Text("교육");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < eduPlan.Length; i++)
                    {
                        txt.Line($"{i + 1}. {eduPlan.ElementAtOrDefault(i) ?? ""}");
                    }
                });

                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < eduResult.Length; i++)
                    {
                        txt.Line($"{i + 1}. {eduResult.ElementAtOrDefault(i) ?? ""}");
                    }
                });

                // 기타 행
                t.Cell().Element(CatCell).Text("기타");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < etcPlan.Length; i++)
                    {
                        txt.Line($"{i + 1}. {etcPlan.ElementAtOrDefault(i) ?? ""}");
                    }
                });

                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < etcResult.Length; i++)
                    {
                        txt.Line($"{i + 1}. {etcResult.ElementAtOrDefault(i) ?? ""}");
                    }
                });
                
                // 표 맨 아래 선
                dec.After()
                    .LineHorizontal(0.7f)
                    .LineColor(Colors.Black);
            });; 
        });  
    }
    
    // 표 그리기 2
    static void SelfQeTable(IContainer container)
    {
        // 헤더(열) 이름
        var cols = new[]
        {
            "구분",
            "로비",
            "화장실",
            "사무실",
            "접견실\n회의실",
            "주차장",
            "비상계단",
            "복도",
            "외곽",
            "계",
            "평균"
        };

        // 점수(구분 제외 10개)
        var scores = new[] { "73.3", "81.8", "89.6", "83", "72.4", "57", "49.8", "91.3", "598.3", "74.4" };

        // 개선안
        var issues = new[]
        {
            "외곽 조형물 청소 미흡 - 이지타올 먼지제거 작업, 고압세척기 작업계획 추가 수립",
            "직원 출입구 특수매트 오점제거 미흡 - 2주1회 매트 세정, 주/1회 세정작업으로 변경",
            "비상구 표지판 유도 등 먼지제거 미흡 - 2인1조 사다리이용 청소방법 교육실시",
            "화장실 대변기 내부 오염물질 제거 미흡 - 미화직원 청소방법 교율실시"
        };

        container.Decoration(dec =>
        {
            // 표 위 외곽선
            dec.Before().LineHorizontal(0.7f).LineColor(Colors.Black);
            
            dec.Content().Table(t =>
            {
                // 열 정의
                t.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(90);
                    for (int i = 0; i < 8; i++) c.RelativeColumn();   // 로비~외곽 (9개)
                    c.RelativeColumn(1.2f);             // 계
                    c.RelativeColumn(1.0f);
                });
                
                // ---- 셀 스타일
                IContainer Grid(IContainer x) => x.Border(1).BorderColor(Colors.Grey.Lighten2);

                IContainer Header(IContainer x) => Grid(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(6).PaddingHorizontal(6)
                    .DefaultTextStyle(TextStyle.Default.SemiBold().FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();

                IContainer Title(IContainer x) => Grid(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(6).PaddingHorizontal(6)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle()
                    .AlignCenter();
                
                
                IContainer Cell(IContainer x) => Grid(x)
                    .PaddingVertical(6).PaddingHorizontal(6)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10))
                    .AlignMiddle().AlignCenter();

                IContainer LeftCell(IContainer x) => Grid(x)
                    .PaddingVertical(6).PaddingHorizontal(6)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10).LineHeight(1.7f))
                    .AlignLeft();

                // 헤더 행
                for (int i = 0; i < cols.Length; i++)
                {
                    t.Cell().Element(Title).Text(cols[i]);
                }
                
                // 점수 행
                t.Cell().Element(Title).Text("점수"); // 첫 칸
                for (int i = 0; i < scores.Length; i++)
                {
                    t.Cell().Element(Cell).Text(scores[i]);
                }

                // 개선방안 행
                t.Cell().Element(Title).Text("주요 문제점 및 개선방안");


                //int spanCount = scores.Count();
                t.Cell().ColumnSpan(10).Element(LeftCell).Text(txt =>
                {
                    for (int i = 0; i < issues.Count(); i++)
                        txt.Line($"{i + 1}. {issues[i]}");
                });
            });
            
            // 표 맨 아래 선
            dec.After()
                .LineHorizontal(0.7f)
                .LineColor(Colors.Black);
        });    
    }
    
    
    // 표 그리기 3
    static void NextMonthlyWorkTable(IContainer container)
    {
        // 정기업무 데이터
        var regular = new[]
        {
            "당월 미실시 계획 사무실 2층 왁스작업",
            "YG타운 거리 바닥 녹제거(호텔 입구쪽, 음식점주변)",
            "클린하우스 대청소",
            "E/V바닥 대리석 광택작업",
            "외곽 트렌치 청소"
        };
        
        // 교육 데이터
        var edu = new[]
        {
            "산업안전보건교육(심폐소생술 및 자동재새동기 사용방법 및 숙지",
            "장비교육(ATLV4300 사용 방법 숙지)"
        };
        
        // 기타 데이터
        var etc = new[]
        {
            "계약선 도급사 산업안전보건 점검",
            "비트코인 자선 행사 준비"
        };

        container.Decoration(dec =>
        {
            dec.Before().LineHorizontal(0.7f).LineColor(Colors.Black);
            
            dec.Content().Table(t =>
            {
                // 컬럼 [구분 | 주요업무]
                t.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(90);
                    c.RelativeColumn();
                });
                
                IContainer Cell(IContainer x) => x
                    .Border(1).BorderColor(Colors.Grey.Lighten2);
                
                // 셀 스타일
                IContainer HeaderCell(IContainer x) => Cell(x)
                    .Background(Colors.Grey.Lighten3)
                    .PaddingVertical(8).PaddingHorizontal(8)
                    //.DefaultTextStyle(TextStyle.Default.SemiBold())
                    .DefaultTextStyle(TextStyle.Default.FontSize(11))
                    .AlignCenter()
                    .AlignMiddle();

                
                // 일반 셀
                IContainer BodyCell(IContainer x) => Cell(x)
                    .PaddingVertical(4).PaddingHorizontal(5)
                    .DefaultTextStyle(TextStyle.Default.FontSize(10).LineHeight(1.7f));

                // --- 헤더
                t.Cell().Element(HeaderCell).Text("구분");
                t.Cell().Element(HeaderCell).Text("주요 업무");

                // --- 정기업무
                t.Cell().Element(HeaderCell).Text("정기 업무");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < regular.Length; i++)
                    {
                        txt.Line($"{i + 1}. {regular[i]}");
                    }
                });

                // --- 교육
                t.Cell().Element(HeaderCell).Text("교육");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < edu.Length; i++)
                    {
                        txt.Line($"{i + 1}. {edu[i]}");
                    }
                });
                
                // --- 기타
                t.Cell().Element(HeaderCell).Text("기타");
                t.Cell().Element(BodyCell).Text(txt =>
                {
                    for (int i = 0; i < etc.Length; i++)
                    {
                        txt.Line($"{i + 1}. {etc[i]}");
                    }
                });
            });
            dec.After().LineHorizontal(0.7f).LineColor(Colors.Black);
        });
        
    }

    #endregion
    #endregion

}


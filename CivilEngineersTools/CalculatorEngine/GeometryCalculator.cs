using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class GeometryCalculator : BaseCalculator
    {
        private string _calculationId;

        public GeometryCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "area_room": Title = "Площадь помещения"; break;
                case "area_walls": Title = "Площадь стен"; break;
                case "area_floor": Title = "Площадь пола"; break;
                case "area_ceiling": Title = "Площадь потолка"; break;
                case "area_roof": Title = "Площадь кровли"; break;
                case "area_facade": Title = "Площадь фасада"; break;
                case "area_finish": Title = "Площадь отделки"; break;
                case "area_glazing": Title = "Площадь остекления"; break;
                case "volume_building": Title = "Строительный объем здания"; break;
                case "volume_excavation": Title = "Объем земляных работ"; break;
                case "volume_monolithic": Title = "Объем монолитных конструкций"; break;
                case "volume_masonry": Title = "Объем кладки"; break;
                case "volume_concrete": Title = "Объем бетонных работ"; break;
                case "volume_bulk": Title = "Объем сыпучих материалов"; break;
                case "perimeter": Title = "Периметр здания"; break;
                case "length_walls": Title = "Длина стен"; break;
                case "length_pipes": Title = "Длина трубопроводов"; break;
                case "length_cables": Title = "Длина кабельных трасс"; break;
                case "length_profiles": Title = "Длина профилей, балок"; break;
                case "length_fence": Title = "Длина забора"; break;
                case "count_bricks": Title = "Количество кирпичей"; break;
                case "count_tiles": Title = "Количество плитки"; break;
                case "count_windows": Title = "Количество оконных блоков"; break;
                case "count_panels": Title = "Количество панелей"; break;
                case "count_steps": Title = "Количество ступеней"; break;
                default: Title = "Геометрический расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "area_room":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    break;

                case "area_walls":
                    AddInput(panel, inputs, "perimeter", "Периметр стен (м):");
                    AddInput(panel, inputs, "height", "Высота стен (м):");
                    AddInput(panel, inputs, "window_area", "Площадь окон (м²):");
                    AddInput(panel, inputs, "door_area", "Площадь дверей (м²):");
                    break;

                case "area_floor":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    break;

                case "area_ceiling":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    break;

                case "area_roof":
                    AddInput(panel, inputs, "length", "Длина ската (м):");
                    AddInput(panel, inputs, "width", "Ширина ската (м):");
                    AddInput(panel, inputs, "slope_angle", "Угол наклона (градусы):");
                    break;

                case "area_facade":
                    AddInput(panel, inputs, "length", "Длина фасада (м):");
                    AddInput(panel, inputs, "height", "Высота фасада (м):");
                    AddInput(panel, inputs, "window_area", "Площадь окон (м²):");
                    AddInput(panel, inputs, "door_area", "Площадь дверей (м²):");
                    AddInput(panel, inputs, "facade_count", "Количество фасадов:");
                    break;

                case "area_finish":
                    AddInput(panel, inputs, "area_surface", "Площадь поверхности (м²):");
                    AddComboBox(panel, comboBoxes, "finish_type", "Тип отделки:", new[] { "Штукатурка", "Покраска", "Обои", "Плитка" });
                    break;

                case "area_glazing":
                    AddInput(panel, inputs, "window_height", "Высота окна (м):");
                    AddInput(panel, inputs, "window_width", "Ширина окна (м):");
                    AddInput(panel, inputs, "windows_count", "Количество окон:");
                    break;

                case "volume_building":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    AddInput(panel, inputs, "height", "Высота (м):");
                    break;

                case "volume_excavation":
                    AddInput(panel, inputs, "length", "Длина котлована (м):");
                    AddInput(panel, inputs, "width", "Ширина котлована (м):");
                    AddInput(panel, inputs, "depth", "Глубина (м):");
                    AddInput(panel, inputs, "slope_coeff", "Коэффициент откоса (0.5 по умолчанию):");
                    break;

                case "volume_monolithic":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    AddInput(panel, inputs, "thickness", "Толщина (м):");
                    AddInput(panel, inputs, "sections_count", "Количество секций:");
                    break;

                case "volume_masonry":
                    AddInput(panel, inputs, "wall_length", "Длина стены (м):");
                    AddInput(panel, inputs, "wall_height", "Высота стены (м):");
                    AddInput(panel, inputs, "wall_thickness", "Толщина стены (м):");
                    AddInput(panel, inputs, "openings_volume", "Объем проемов (м³):");
                    break;

                case "volume_concrete":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    AddInput(panel, inputs, "height", "Высота (м):");
                    AddComboBox(panel, comboBoxes, "concrete_type", "Тип бетона:", new[] { "Тяжелый", "Легкий", "Мелкозернистый" });
                    break;

                case "volume_bulk":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    AddInput(panel, inputs, "height", "Высота слоя (м):");
                    AddComboBox(panel, comboBoxes, "material_bulk", "Материал:", new[] { "Песок", "Щебень", "Гравий", "Керамзит", "Грунт" });
                    break;

                case "perimeter":
                    AddInput(panel, inputs, "length", "Длина (м):");
                    AddInput(panel, inputs, "width", "Ширина (м):");
                    break;

                case "length_walls":
                    AddInput(panel, inputs, "wall_lengths", "Длины всех стен через запятую (м):");
                    break;

                case "length_pipes":
                    AddInput(panel, inputs, "horizontal_length", "Горизонтальная длина (м):");
                    AddInput(panel, inputs, "vertical_length", "Вертикальная длина (м):");
                    AddInput(panel, inputs, "bends_count", "Количество поворотов:");
                    break;

                case "length_cables":
                    AddInput(panel, inputs, "route_length", "Длина трассы (м):");
                    AddInput(panel, inputs, "reserve_percent", "Запас (%):");
                    break;

                case "length_profiles":
                    AddInput(panel, inputs, "profiles_count", "Количество профилей:");
                    AddInput(panel, inputs, "profile_length", "Длина одного профиля (м):");
                    break;

                case "length_fence":
                    AddInput(panel, inputs, "side1", "Сторона 1 (м):");
                    AddInput(panel, inputs, "side2", "Сторона 2 (м):");
                    AddInput(panel, inputs, "side3", "Сторона 3 (м):");
                    AddInput(panel, inputs, "side4", "Сторона 4 (м):");
                    AddInput(panel, inputs, "gate_width", "Ширина ворот (м):");
                    AddInput(panel, inputs, "wicket_width", "Ширина калитки (м):");
                    break;

                case "count_bricks":
                    AddInput(panel, inputs, "wall_area", "Площадь стены (м²):");
                    AddInput(panel, inputs, "brick_length", "Длина кирпича (мм):");
                    AddInput(panel, inputs, "brick_height", "Высота кирпича (мм):");
                    AddInput(panel, inputs, "mortar_thickness", "Толщина шва (мм):");
                    AddComboBox(panel, comboBoxes, "masonry_type", "Тип кладки:", new[] { "В полкирпича", "В кирпич", "В полтора кирпича", "В два кирпича" });
                    break;

                case "count_tiles":
                    AddInput(panel, inputs, "floor_area", "Площадь пола/стены (м²):");
                    AddInput(panel, inputs, "tile_length", "Длина плитки (мм):");
                    AddInput(panel, inputs, "tile_width", "Ширина плитки (мм):");
                    AddInput(panel, inputs, "waste_percent", "Запас на подрезку (%):");
                    break;

                case "count_windows":
                    AddInput(panel, inputs, "opening_width", "Ширина проема (м):");
                    AddInput(panel, inputs, "opening_height", "Высота проема (м):");
                    AddInput(panel, inputs, "openings_count", "Количество проемов:");
                    break;

                case "count_panels":
                    AddInput(panel, inputs, "wall_area", "Площадь стены (м²):");
                    AddInput(panel, inputs, "panel_width", "Ширина панели (мм):");
                    AddInput(panel, inputs, "panel_height", "Высота панели (мм):");
                    break;

                case "count_steps":
                    AddInput(panel, inputs, "floor_height", "Высота этажа (м):");
                    AddInput(panel, inputs, "riser_height", "Высота подступенка (мм):");
                    AddInput(panel, inputs, "flights_count", "Количество маршей:");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;
            string additionalInfo = "";

            switch (_calculationId)
            {
                case "area_room":
                    result = GetValue(d, "length") * GetValue(d, "width");
                    return $"Площадь помещения: {result:F2} м²";

                case "area_walls":
                    double perimeter = GetValue(d, "perimeter");
                    double height = GetValue(d, "height");
                    double windowArea = GetValue(d, "window_area");
                    double doorArea = GetValue(d, "door_area");
                    result = (perimeter * height) - windowArea - doorArea;
                    return $"Площадь стен: {result:F2} м²\nПериметр: {perimeter:F2} м\nВысота: {height:F2} м\nПроемы: {windowArea + doorArea:F2} м²";

                case "area_floor":
                    result = GetValue(d, "length") * GetValue(d, "width");
                    return $"Площадь пола: {result:F2} м²";

                case "area_ceiling":
                    result = GetValue(d, "length") * GetValue(d, "width");
                    return $"Площадь потолка: {result:F2} м²";

                case "area_roof":
                    double slopeAngle = GetValue(d, "slope_angle");
                    double roofWidth = GetValue(d, "width");
                    double actualWidth = roofWidth / Math.Cos(slopeAngle * Math.PI / 180);
                    result = GetValue(d, "length") * actualWidth;
                    return $"Площадь кровли: {result:F2} м²\nШирина ската с учетом уклона: {actualWidth:F2} м\nУклон: {slopeAngle:F1}°";

                case "area_facade":
                    double facadeLength = GetValue(d, "length");
                    double facadeHeight = GetValue(d, "height");
                    double windowAreaFac = GetValue(d, "window_area");
                    double doorAreaFac = GetValue(d, "door_area");
                    int facadeCount = (int)GetValue(d, "facade_count");
                    if (facadeCount == 0) facadeCount = 1;
                    result = ((facadeLength * facadeHeight) - windowAreaFac - doorAreaFac) * facadeCount;
                    return $"Площадь фасадов: {result:F2} м²\nКоличество фасадов: {facadeCount}\nПлощадь одного фасада: {facadeLength * facadeHeight:F2} м²\nПроемы: {windowAreaFac + doorAreaFac:F2} м²";

                case "area_finish":
                    double areaSurface = GetValue(d, "area_surface");
                    string finishType = GetStringValue(s, "finish_type");
                    double materialConsumption = 0;
                    if (finishType == "штукатурка") materialConsumption = areaSurface * 8.5;
                    else if (finishType == "покраска") materialConsumption = areaSurface * 0.15;
                    else if (finishType == "обои") materialConsumption = areaSurface / 5;
                    else if (finishType == "плитка") materialConsumption = areaSurface * 1.05;
                    result = areaSurface;
                    return $"Площадь отделки: {result:F2} м²\nТип отделки: {finishType}\nОриентировочный расход материала: {materialConsumption:F1} ед.";

                case "area_glazing":
                    double windowH = GetValue(d, "window_height");
                    double windowW = GetValue(d, "window_width");
                    int windowsCount = (int)GetValue(d, "windows_count");
                    if (windowsCount == 0) windowsCount = 1;
                    result = windowH * windowW * windowsCount;
                    return $"Площадь остекления: {result:F2} м²\nКоличество окон: {windowsCount}\nПлощадь одного окна: {windowH * windowW:F2} м²";

                case "volume_building":
                    result = GetValue(d, "length") * GetValue(d, "width") * GetValue(d, "height");
                    return $"Строительный объем: {result:F2} м³";

                case "volume_excavation":
                    double slope = GetValue(d, "slope_coeff");
                    if (slope == 0) slope = 0.5;
                    double depthVal = GetValue(d, "depth");
                    double lengthVal = GetValue(d, "length");
                    double widthVal = GetValue(d, "width");
                    double topLength = lengthVal + 2 * slope * depthVal;
                    double topWidth = widthVal + 2 * slope * depthVal;
                    double bottomArea = lengthVal * widthVal;
                    double topArea = topLength * topWidth;
                    double midArea = ((lengthVal + topLength) / 2) * ((widthVal + topWidth) / 2);
                    result = depthVal / 6 * (bottomArea + topArea + 4 * midArea);
                    return $"Объем земляных работ: {result:F2} м³\nВерхний размер: {topLength:F2} x {topWidth:F2} м\nНижний размер: {lengthVal:F2} x {widthVal:F2} м\nГлубина: {depthVal:F2} м\nКоэффициент откоса: {slope}";

                case "volume_monolithic":
                    double monoLength = GetValue(d, "length");
                    double monoWidth = GetValue(d, "width");
                    double monoThickness = GetValue(d, "thickness");
                    int sectionsCount = (int)GetValue(d, "sections_count");
                    if (sectionsCount == 0) sectionsCount = 1;
                    result = monoLength * monoWidth * monoThickness * sectionsCount;
                    return $"Объем монолитных конструкций: {result:F2} м³\nКоличество секций: {sectionsCount}\nОбъем одной секции: {monoLength * monoWidth * monoThickness:F2} м³";

                case "volume_masonry":
                    double wallL = GetValue(d, "wall_length");
                    double wallH = GetValue(d, "wall_height");
                    double wallT = GetValue(d, "wall_thickness");
                    double openingsVol = GetValue(d, "openings_volume");
                    result = (wallL * wallH * wallT) - openingsVol;
                    return $"Объем кладки: {result:F2} м³\nДлина стены: {wallL:F2} м\nВысота: {wallH:F2} м\nТолщина: {wallT:F2} м\nОбъем проемов: {openingsVol:F2} м³";

                case "volume_concrete":
                    double concL = GetValue(d, "length");
                    double concW = GetValue(d, "width");
                    double concH = GetValue(d, "height");
                    string concreteType = GetStringValue(s, "concrete_type");
                    result = concL * concW * concH;
                    double cementConsumption = concreteType == "тяжелый" ? result * 350 : (concreteType == "легкий" ? result * 280 : result * 320);
                    return $"Объем бетона: {result:F2} м³\nТип бетона: {concreteType}\nОриентировочный расход цемента: {cementConsumption:F0} кг";

                case "volume_bulk":
                    double bulkL = GetValue(d, "length");
                    double bulkW = GetValue(d, "width");
                    double bulkH = GetValue(d, "height");
                    string bulkMaterial = GetStringValue(s, "material_bulk");
                    result = bulkL * bulkW * bulkH;
                    double density = 1500;
                    if (bulkMaterial == "песок") density = 1440;
                    else if (bulkMaterial == "щебень") density = 1400;
                    else if (bulkMaterial == "гравий") density = 1500;
                    else if (bulkMaterial == "керамзит") density = 400;
                    else if (bulkMaterial == "грунт") density = 1600;
                    double weight = result * density;
                    return $"Объем сыпучего материала: {result:F2} м³\nТип: {bulkMaterial}\nВес: {weight:F0} кг ({weight / 1000:F2} т)";

                case "perimeter":
                    result = 2 * (GetValue(d, "length") + GetValue(d, "width"));
                    return $"Периметр здания: {result:F2} м";

                case "length_walls":
                    string wallsLengthStr = GetStringValue(s, "wall_lengths");
                    double totalLength = 0;
                    if (!string.IsNullOrEmpty(wallsLengthStr))
                    {
                        string[] lengths = wallsLengthStr.Split(',');
                        foreach (string len in lengths)
                        {
                            if (double.TryParse(len, out double l)) totalLength += l;
                        }
                    }
                    result = totalLength;
                    return $"Общая длина стен: {result:F2} м";

                case "length_pipes":
                    double horizLength = GetValue(d, "horizontal_length");
                    double vertLength = GetValue(d, "vertical_length");
                    int bends = (int)GetValue(d, "bends_count");
                    result = horizLength + vertLength + bends * 0.5;
                    return $"Общая длина трубопровода: {result:F2} м\nГоризонтальный участок: {horizLength:F2} м\nВертикальный участок: {vertLength:F2} м\nКоличество поворотов: {bends} (добавлено {bends * 0.5:F1} м)";

                case "length_cables":
                    double routeLen = GetValue(d, "route_length");
                    double reserve = GetValue(d, "reserve_percent");
                    if (reserve == 0) reserve = 10;
                    result = routeLen * (1 + reserve / 100);
                    return $"Длина кабеля с запасом: {result:F2} м\nДлина трассы: {routeLen:F2} м\nЗапас: {reserve:F0}%";

                case "length_profiles":
                    int profilesCount = (int)GetValue(d, "profiles_count");
                    double profileLen = GetValue(d, "profile_length");
                    if (profilesCount == 0) profilesCount = 1;
                    result = profilesCount * profileLen;
                    return $"Общая длина профилей: {result:F2} м\nКоличество профилей: {profilesCount}\nДлина одного профиля: {profileLen:F2} м";

                case "length_fence":
                    double s1 = GetValue(d, "side1");
                    double s2 = GetValue(d, "side2");
                    double s3 = GetValue(d, "side3");
                    double s4 = GetValue(d, "side4");
                    double gateW = GetValue(d, "gate_width");
                    double wicketW = GetValue(d, "wicket_width");
                    result = s1 + s2 + s3 + s4 - gateW - wicketW;
                    additionalInfo = gateW > 0 ? $"\nВорота: {gateW:F2} м\nКалитка: {wicketW:F2} м" : "";
                    return $"Длина забора: {result:F2} м{additionalInfo}";

                case "count_bricks":
                    double wallAreaBrick = GetValue(d, "wall_area");
                    double brickLength = GetValue(d, "brick_length") / 1000;
                    double brickHeight = GetValue(d, "brick_height") / 1000;
                    double mortarThick = GetValue(d, "mortar_thickness") / 1000;
                    string masonryType = GetStringValue(s, "masonry_type");
                    double brickArea = (brickLength + mortarThick) * (brickHeight + mortarThick);
                    double bricksPerM2 = 1 / brickArea;
                    double thicknessFactor = masonryType == "в полкирпича" ? 1 :
                                             (masonryType == "в кирпич" ? 2 :
                                             (masonryType == "в полтора кирпича" ? 3 : 4));
                    result = Math.Ceiling(wallAreaBrick * bricksPerM2 * thicknessFactor);
                    return $"Требуется кирпичей: {result} шт.\nПлощадь стены: {wallAreaBrick} м²\nТип кладки: {masonryType}\nКирпичей на 1 м²: {bricksPerM2:F0}\nРекомендуется купить с запасом +5%: {Math.Ceiling(result * 1.05)} шт.";

                case "count_tiles":
                    double floorAreaTile = GetValue(d, "floor_area");
                    double tileL = GetValue(d, "tile_length") / 1000;
                    double tileW = GetValue(d, "tile_width") / 1000;
                    double wastePercent = GetValue(d, "waste_percent");
                    if (wastePercent == 0) wastePercent = 10;
                    double tileArea = tileL * tileW;
                    result = Math.Ceiling(floorAreaTile / tileArea * (1 + wastePercent / 100));
                    return $"Требуется плитки: {result} шт.\nПлощадь облицовки: {floorAreaTile} м²\nРазмер плитки: {tileL * 1000:F0}x{tileW * 1000:F0} мм\nПлощадь одной плитки: {tileArea:F3} м²\nЗапас на подрезку: {wastePercent:F0}%";

                case "count_windows":
                    double openingW = GetValue(d, "opening_width");
                    double openingH = GetValue(d, "opening_height");
                    int openingsCountWin = (int)GetValue(d, "openings_count");
                    if (openingsCountWin == 0) openingsCountWin = 1;
                    result = openingsCountWin;
                    return $"Количество оконных/дверных блоков: {result} шт.\nРазмер проема: {openingW:F2}x{openingH:F2} м\nПлощадь остекления: {openingW * openingH * result:F2} м²";

                case "count_panels":
                    double wallAreaPanel = GetValue(d, "wall_area");
                    double panelW = GetValue(d, "panel_width") / 1000;
                    double panelH = GetValue(d, "panel_height") / 1000;
                    double panelArea = panelW * panelH;
                    result = Math.Ceiling(wallAreaPanel / panelArea);
                    return $"Требуется панелей: {result} шт.\nПлощадь стены: {wallAreaPanel} м²\nРазмер панели: {panelW * 1000:F0}x{panelH * 1000:F0} мм\nПлощадь одной панели: {panelArea:F2} м²";

                case "count_steps":
                    double floorHStep = GetValue(d, "floor_height");
                    double riserH = GetValue(d, "riser_height") / 1000;
                    int flightsCount = (int)GetValue(d, "flights_count");
                    if (flightsCount == 0) flightsCount = 1;
                    if (riserH == 0) riserH = 0.15;
                    int stepsPerFlight = (int)Math.Ceiling(floorHStep / riserH);
                    result = stepsPerFlight * flightsCount;
                    return $"Количество ступеней: {result}\nВысота этажа: {floorHStep} м\nВысота подступенка: {riserH * 1000:F0} мм\nСтупеней на марш: {stepsPerFlight}\nКоличество маршей: {flightsCount}";
            }

            return "Расчет не найден";
        }

        private double GetValue(Dictionary<string, double> d, string key)
        {
            return d.ContainsKey(key) ? d[key] : 0;
        }

        private string GetStringValue(Dictionary<string, string> s, string key)
        {
            return s.ContainsKey(key) ? s[key] : "";
        }
    }
}
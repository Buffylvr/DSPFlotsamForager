# FlotsamForager: writes lang/<code>.txt. Run: py lang/translate.py <extract file>
# Written by an AI language model, best effort. Keyed by the English text (tools/lang_extract.py output over src/);
# a text missing here stops the run with its name, so new strings cannot shift the others.
import sys, os
here = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(here, '..', '..', 'tools'))
from lang_write import write, entries

EN = ['small celestial bodies', 'Found {0} of {1}.', 'Target: {0}, {1}', 'Clear', 'All', 'Not found', 'Found',
      'Ready to collect', 'Star map: show all detected small celestial bodies', 'once only', 'no cooldown',
      'again after {0}', 'Each collection gives: {0} ({1}).', 'Object', 'State', 'Distance', 'Near star', 'Collect',
      'Target', 'Go', 'found', 'detected', 'not found', '{0} ({1})', 'collect now', 'collected', 'in {0}', 'ready',
      'Nothing matches.', 'Showing the nearest {0} of {1}.', '{0} shown, nearest first. Collect within 500 m.',
      'Close', '{0:0.0} AU', '{0:0.00} LY', '{0} min', '{0} h {1:00} min']

TR = {
 'fr': ['petits corps célestes', '{0} trouvés sur {1}.', 'Cible : {0}, {1}', 'Effacer', 'Tout', 'Non trouvés', 'Trouvés',
        'Prêts à collecter', 'Carte stellaire : afficher tous les petits corps célestes détectés', 'une seule fois', 'sans délai',
        'de nouveau après {0}', 'Chaque collecte donne : {0} ({1}).', 'Objet', 'État', 'Distance', 'Étoile proche', 'Collecte',
        'Cibler', 'Aller', 'trouvé', 'détecté', 'non trouvé', '{0} ({1})', 'à collecter', 'collecté', 'dans {0}', 'prêt',
        'Aucun résultat.', 'Les {0} plus proches sur {1}.', '{0} affichés, du plus proche au plus lointain. Collecte à moins de 500 m.',
        'Fermer', '{0:0.0} UA', '{0:0.00} AL', '{0} min', '{0} h {1:00} min'],
 'de': ['kleine Himmelskörper', '{0} von {1} gefunden.', 'Ziel: {0}, {1}', 'Löschen', 'Alle', 'Nicht gefunden', 'Gefunden',
        'Bereit zum Sammeln', 'Sternkarte: alle entdeckten kleinen Himmelskörper zeigen', 'nur einmal', 'keine Abklingzeit',
        'wieder nach {0}', 'Jede Sammlung gibt: {0} ({1}).', 'Objekt', 'Status', 'Entfernung', 'Nächster Stern', 'Sammeln',
        'Anvisieren', 'Los', 'gefunden', 'entdeckt', 'nicht gefunden', '{0} ({1})', 'jetzt sammeln', 'gesammelt', 'in {0}', 'bereit',
        'Keine Treffer.', 'Die nächsten {0} von {1}.', '{0} angezeigt, nächste zuerst. Sammeln innerhalb von 500 m.',
        'Schließen', '{0:0.0} AE', '{0:0.00} Lj', '{0} Min.', '{0} Std. {1:00} Min.'],
 'es': ['cuerpos celestes menores', 'Encontrados {0} de {1}.', 'Objetivo: {0}, {1}', 'Borrar', 'Todos', 'No encontrados', 'Encontrados',
        'Listos para recoger', 'Mapa estelar: mostrar todos los cuerpos celestes menores detectados', 'solo una vez', 'sin espera',
        'de nuevo tras {0}', 'Cada recogida da: {0} ({1}).', 'Objeto', 'Estado', 'Distancia', 'Estrella cercana', 'Recoger',
        'Fijar', 'Ir', 'encontrado', 'detectado', 'no encontrado', '{0} ({1})', 'recoger ya', 'recogido', 'en {0}', 'listo',
        'Ningún resultado.', 'Los {0} más cercanos de {1}.', '{0} mostrados, del más cercano al más lejano. Recoger a menos de 500 m.',
        'Cerrar', '{0:0.0} UA', '{0:0.00} AL', '{0} min', '{0} h {1:00} min'],
 'ja': ['小天体', '{1} 個中 {0} 個発見。', '目標：{0}、{1}', '解除', 'すべて', '未発見', '発見済み',
        '回収可能', '星図：探知済みの小天体をすべて表示', '1回のみ', 'クールダウンなし',
        '{0} 後に再回収', '回収ごとに：{0}（{1}）', '対象', '状態', '距離', '近くの恒星', '回収',
        '目標設定', '移動', '発見済み', '探知済み', '未発見', '{0}（{1}）', '今すぐ回収', '回収済み', 'あと {0}', '準備完了',
        '該当なし。', '{1} 個中、近い順に {0} 個を表示。', '{0} 個を近い順に表示。500 m 以内で回収。',
        '閉じる', '{0:0.0} AU', '{0:0.00} 光年', '{0} 分', '{0} 時間 {1:00} 分'],
 'ko': ['소천체', '{1}개 중 {0}개 발견.', '목표: {0}, {1}', '해제', '전체', '미발견', '발견됨',
        '수집 가능', '성도: 탐지된 소천체 모두 표시', '1회만', '재사용 대기 없음',
        '{0} 후 다시', '수집할 때마다: {0} ({1}).', '대상', '상태', '거리', '가까운 항성', '수집',
        '목표 지정', '이동', '발견됨', '탐지됨', '미발견', '{0} ({1})', '지금 수집', '수집됨', '{0} 후', '준비됨',
        '해당 항목 없음.', '{1}개 중 가장 가까운 {0}개 표시.', '{0}개 표시, 가까운 순. 500 m 이내에서 수집.',
        '닫기', '{0:0.0} AU', '{0:0.00} 광년', '{0}분', '{0}시간 {1:00}분'],
 'ru': ['малые небесные тела', 'Найдено {0} из {1}.', 'Цель: {0}, {1}', 'Сбросить', 'Все', 'Не найдены', 'Найдены',
        'Можно собрать', 'Звёздная карта: показывать все обнаруженные малые небесные тела', 'только один раз', 'без перезарядки',
        'снова через {0}', 'Каждый сбор даёт: {0} ({1}).', 'Объект', 'Состояние', 'Расстояние', 'Ближайшая звезда', 'Сбор',
        'Цель', 'Лететь', 'найден', 'обнаружен', 'не найден', '{0} ({1})', 'собрать сейчас', 'собрано', 'через {0}', 'готово',
        'Ничего не найдено.', 'Ближайшие {0} из {1}.', 'Показано: {0}, ближайшие первыми. Сбор в пределах 500 м.',
        'Закрыть', '{0:0.0} а. е.', '{0:0.00} св. г.', '{0} мин', '{0} ч {1:00} мин'],
}

HEADER = {
 'fr': '# FlotsamForager - français. Traduit par un modèle de langage IA, au mieux.',
 'de': '# FlotsamForager - Deutsch. Von einem KI-Sprachmodell übersetzt, nach bestem Bemühen.',
 'es': '# FlotsamForager - español. Traducido por un modelo de lenguaje de IA, lo mejor posible.',
 'ja': '# FlotsamForager - 日本語。AI 言語モデルによる翻訳（ベストエフォート）。',
 'ko': '# FlotsamForager - 한국어. AI 언어 모델 번역(최선을 다한 번역).',
 'ru': '# FlotsamForager - русский. Переведено языковой моделью ИИ, насколько возможно.',
}

ens = entries(sys.argv[1])
for code, lst in TR.items():
    assert len(lst) == len(EN), (code, len(lst))
    d = dict(zip(EN, lst))
    missing = [e for e in ens if e not in d]
    if missing: sys.exit(f'{code}: no translation for: {missing}')
    write(sys.argv[1], os.path.join(here, code + '.txt'), [d[e] for e in ens], HEADER[code])

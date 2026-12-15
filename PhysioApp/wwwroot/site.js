const $id = id => document.getElementById(id);

// Pain area marks
const svg = $id('body');
if (svg) {
  let marks = [];
  try { marks = JSON.parse($id('PainMarks').value) || []; } catch { }
  const draw = () => $id('marks').innerHTML =
    marks.map((m, i) => `<circle data-i="${i}" cx="${Number(m[0])}" cy="${Number(m[1])}" r="8"/>`).join('');
  draw();
  if (svg.dataset.edit === 'true') svg.addEventListener('click', e => {
    if (e.target.dataset.i !== undefined) marks.splice(e.target.dataset.i, 1);
    else {
      const p = new DOMPoint(e.clientX, e.clientY).matrixTransform(svg.getScreenCTM().inverse());
      marks.push([Math.round(p.x), Math.round(p.y)]);
    }
    $id('PainMarks').value = JSON.stringify(marks);
    draw();
  });
}

// Live BMI and next visit date
if ($id('bmi')) {
  const num = id => Number($id(id).value);
  const bmi = () => {
    const h = num('HeightCm') / 100, w = num('WeightKg');
    $id('bmi').value = h && w ? (w / (h * h)).toFixed(1) : '';
  };
  const next = () => {
    const days = num('FollowUpDays') || num('ReviewWeeks') * 7 || ($id('OncePerWeek').checked ? 7 : 0);
    const d = new Date($id('VisitDate').value);
    if (isNaN(d)) return;
    d.setUTCDate(d.getUTCDate() + days);
    $id('NextVisitDate').value = days ? d.toISOString().slice(0, 10) : '';
  };
  ['HeightCm', 'WeightKg'].forEach(i => $id(i).addEventListener('input', bmi));
  ['FollowUpDays', 'ReviewWeeks', 'OncePerWeek', 'VisitDate'].forEach(i => $id(i).addEventListener('change', next));
}

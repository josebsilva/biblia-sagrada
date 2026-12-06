import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Timeline } from './timeline';
import { BookStudy } from '../core/models';

const BOOK: BookStudy = {
  book: 'GEN',
  name: 'Gênesis',
  events: [
    {
      id: 'chamado-abraao', order: 60, period: 'Patriarcas', title: 'O chamado de Abrão',
      reference: 'Gn 12:1-9', summary: 'Resumo curto', detail: 'Texto aprofundado',
      dating: [{ chronology: 'tradicional', label: 'c. 2091 a.C.', basis: 'base' }],
      people: ['abraao'], places: ['ur'], crossReferences: ['Hb 11:8'], curiosities: [],
    },
  ],
  people: [{ id: 'abraao', name: 'Abraão', meaning: null, father: null, mother: null, spouses: [], ageAtDeath: 175, references: [], summary: '' }],
  places: [{ id: 'ur', name: 'Ur', modernName: null, latitude: 1, longitude: 1, certainty: 'provavel', references: [], summary: '', findings: [] }],
};

describe('Timeline', () => {
  async function setup() {
    TestBed.configureTestingModule({
      imports: [Timeline],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const fixture = TestBed.createComponent(Timeline);
    fixture.detectChanges();
    TestBed.inject(HttpTestingController).expectOne('/api/livros/genesis').flush(BOOK);
    await fixture.whenStable();
    fixture.detectChanges();
    return { fixture, el: fixture.nativeElement as HTMLElement };
  }

  it('lista os eventos agrupados por período', async () => {
    const { el } = await setup();
    expect(el.querySelector('.periodo h2')?.textContent).toContain('Patriarcas');
    expect(el.querySelector('.evento .titulo')?.textContent).toContain('O chamado de Abrão');
  });

  it('abre o painel e mostra o detalhe só no modo aprofundado', async () => {
    const { fixture, el } = await setup();

    (el.querySelector('.evento') as HTMLButtonElement).click();
    fixture.detectChanges();
    const painel = () => el.querySelector('.painel')?.textContent ?? '';
    expect(painel()).toContain('Ur');
    expect(painel()).not.toContain('Texto aprofundado');

    (el.querySelectorAll('.alternar button')[1] as HTMLButtonElement).click();
    fixture.detectChanges();
    expect(painel()).toContain('Texto aprofundado');
  });
});

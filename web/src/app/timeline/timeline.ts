import { Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { catchError, of, switchMap } from 'rxjs';
import { StudyApi } from '../core/study-api';
import { BookStudy, Person, Place, StudyEvent } from '../core/models';

type Depth = 'resumo' | 'aprofundado';

const CERTAINTY_LABELS: Record<string, string> = {
  alta: 'Identificação segura',
  provavel: 'Identificação provável',
  debatida: 'Identificação debatida',
  tradicional: 'Identificação tradicional',
  regiao: 'Região aproximada',
  desconhecida: 'Localização desconhecida',
};

@Component({
  selector: 'app-timeline',
  templateUrl: './timeline.html',
  styleUrl: './timeline.scss',
})
export class Timeline {
  private readonly api = inject(StudyApi);

  /** Id do livro na rota (ex.: "genesis"). */
  readonly livro = input('genesis');

  protected readonly depth = signal<Depth>('resumo');
  protected readonly selectedId = signal<string | null>(null);
  protected readonly loadError = signal(false);

  protected readonly book = toSignal(
    toObservable(this.livro).pipe(
      switchMap((id) =>
        this.api.book(id).pipe(
          catchError(() => {
            this.loadError.set(true);
            return of(null);
          }),
        ),
      ),
    ),
    { initialValue: null as BookStudy | null },
  );

  protected readonly periods = computed(() => {
    const groups = new Map<string, StudyEvent[]>();
    for (const e of this.book()?.events ?? []) {
      groups.set(e.period, [...(groups.get(e.period) ?? []), e]);
    }
    return [...groups].map(([name, events]) => ({ name, events }));
  });

  protected readonly selected = computed(
    () => this.book()?.events.find((e) => e.id === this.selectedId()) ?? null,
  );

  protected readonly selectedPeople = computed(() => this.lookup(this.book()?.people, this.selected()?.people));
  protected readonly selectedPlaces = computed(() => this.lookup(this.book()?.places, this.selected()?.places));

  protected select(event: StudyEvent): void {
    this.selectedId.set(this.selectedId() === event.id ? null : event.id);
  }

  protected certainty(place: Place): string {
    return CERTAINTY_LABELS[place.certainty] ?? place.certainty;
  }

  protected personName(id: string | null): string | null {
    return id ? (this.book()?.people.find((p: Person) => p.id === id)?.name ?? id) : null;
  }

  private lookup<T extends { id: string }>(items: T[] | undefined, ids: string[] | undefined): T[] {
    return (ids ?? []).map((id) => items?.find((i) => i.id === id)).filter((i): i is T => !!i);
  }
}

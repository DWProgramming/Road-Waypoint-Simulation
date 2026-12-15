# Road Waypoint Simulation (Unity)

Unity 환경에서 도로 네트워크 위의 **Waypoint 기반 주행**, **구역(Tag/Trigger) 기반 오디오 연출**, 그리고 **PIP(Picture-in-Picture) 멀티 카메라 뷰**를 구현한 3D 시뮬레이션 프로젝트입니다.

---

## 주요 기능

- **Waypoint 기반 도로 주행 시스템**
  - 도로 구간별 Waypoint 노드를 따라 차량이 이동 및 회전
  - 경로 분기 및 순환 주행 시뮬레이션 지원
- **구역 감지 기반 사운드 트리거 (`Collider` + `Tag`)**
  - 특정 도로 구간(`Is Trigger` + 지정 `Tag`) 진입 시에만 오디오 이벤트 활성화
  - `AudioSource.PlayOneShot`을 활용한 단발성 효과음(차량·항공기 등) 주기/랜덤 재생
- **PIP(Picture-in-Picture) 멀티 카메라 구성**
  - 메인 카메라(전체 뷰)와 서브 카메라(`Viewport Rect` / `Depth` 분리)를 동시 렌더링하여 추적 뷰 또는 보조 시점 제공

---

## 프로젝트 구조

```text
Assets/
├── Scripts/          # Waypoint 이동, 트리거 사운드 제어 스크립트
├── Scenes/           # SimulationScene 등 메인 실행 씬
└── Audio/            # 차량 및 항공기 효과음 클립
```
---

<img width="1280" height="800" alt="image" src="https://github.com/user-attachments/assets/4e1876ef-9892-4994-9872-5306d0a2696d" />
